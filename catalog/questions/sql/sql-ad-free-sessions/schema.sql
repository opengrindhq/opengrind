CREATE TABLE playback_sessions (
  session_id  INTEGER PRIMARY KEY,
  viewer_id   INTEGER NOT NULL,   -- the viewer who watched this session
  started_at  TEXT NOT NULL,      -- 'YYYY-MM-DD HH:MM:SS'
  ended_at    TEXT NOT NULL       -- 'YYYY-MM-DD HH:MM:SS'; never earlier than started_at
);

CREATE TABLE ad_impressions (
  impression_id INTEGER PRIMARY KEY,
  viewer_id     INTEGER NOT NULL, -- the viewer who was shown the ad
  shown_at      TEXT NOT NULL     -- 'YYYY-MM-DD HH:MM:SS'; several rows may share a time
);
