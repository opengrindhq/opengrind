CREATE TABLE florist_online (
  sold_on  TEXT NOT NULL,   -- 'YYYY-MM-DD', the day of the website sale
  bouquet  TEXT NOT NULL,   -- name of the bouquet sold
  price    REAL NOT NULL    -- pounds paid
);

CREATE TABLE florist_counter (
  price    REAL NOT NULL,   -- pounds paid
  bouquet  TEXT NOT NULL,   -- name of the bouquet sold
  sold_on  TEXT NOT NULL    -- 'YYYY-MM-DD', the day of the counter sale
);
