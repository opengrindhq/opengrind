CREATE TABLE checkins (
  checkin_id  INTEGER PRIMARY KEY,
  member_code TEXT NOT NULL,   -- the member who came in
  visit_day   TEXT NOT NULL    -- 'YYYY-MM-DD'; one row is one visit, so a member can appear twice on one day
);

CREATE TABLE shop_sales (
  sale_id     INTEGER PRIMARY KEY,
  member_code TEXT NOT NULL,   -- the member who bought
  sale_day    TEXT NOT NULL,   -- 'YYYY-MM-DD'
  amount      REAL NOT NULL    -- pounds paid for this purchase
);
