CREATE TABLE page_clicks (
  click_id   INTEGER PRIMARY KEY,
  member     TEXT NOT NULL,   -- name of the person who clicked
  clicked_at TEXT NOT NULL    -- moment of the click, 'YYYY-MM-DD HH:MM:SS'
);
