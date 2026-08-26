// api.js — shared API helper used by all pages
const API_BASE = 'http://localhost:5000/api';

function getToken() {
  return localStorage.getItem('petcare_token');
}

function getUser() {
  const u = localStorage.getItem('petcare_user');
  return u ? JSON.parse(u) : null;
}

function authHeaders() {
  return {
    'Content-Type': 'application/json',
    'Authorization': `Bearer ${getToken()}`
  };
}

async function apiGet(path) {
  const res = await fetch(API_BASE + path, { headers: authHeaders() });
  if (res.status === 401) { window.location.href = 'login.html'; return null; }
  if (!res.ok) throw new Error(await res.text());
  return res.json();
}

async function apiPost(path, body) {
  const res = await fetch(API_BASE + path, { method: 'POST', headers: authHeaders(), body: JSON.stringify(body) });
  if (res.status === 401) { window.location.href = 'login.html'; return null; }
  if (!res.ok) throw new Error(await res.text());
  return res.json();
}

async function apiPut(path, body) {
  const res = await fetch(API_BASE + path, { method: 'PUT', headers: authHeaders(), body: JSON.stringify(body) });
  if (res.status === 401) { window.location.href = 'login.html'; return null; }
  if (!res.ok) throw new Error(await res.text());
  return res.json();
}

async function apiDelete(path) {
  const res = await fetch(API_BASE + path, { method: 'DELETE', headers: authHeaders() });
  if (res.status === 401) { window.location.href = 'login.html'; return null; }
  if (!res.ok) throw new Error(await res.text());
}

function showToast(msg, type = 'success') {
  const toast = document.createElement('div');
  toast.style.cssText = `position:fixed;top:20px;right:20px;padding:12px 20px;border-radius:6px;color:#fff;font-size:0.9rem;z-index:9999;
    background:${type === 'success' ? '#27ae60' : '#c0392b'};box-shadow:0 4px 12px rgba(0,0,0,.2)`;
  toast.textContent = msg;
  document.body.appendChild(toast);
  setTimeout(() => toast.remove(), 3000);
}

// Guard: redirect to login if no token (skip on login page)
if (!window.location.pathname.includes('login.html') && !getToken()) {
  window.location.href = 'login.html';
}

// Show logged in user
document.addEventListener('DOMContentLoaded', () => {
  const user = getUser();
  const el = document.getElementById('welcome-user');
  if (el && user) el.textContent = `Welcome, ${user.username}`;
  
  // Logout
  document.querySelectorAll('.logout-link').forEach(a => {
    a.addEventListener('click', e => {
      e.preventDefault();
      localStorage.removeItem('petcare_token');
      localStorage.removeItem('petcare_user');
      window.location.href = 'login.html';
    });
  });
});
