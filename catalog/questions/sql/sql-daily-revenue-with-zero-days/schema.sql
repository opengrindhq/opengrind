CREATE TABLE ferry_tickets (
  ticket_id INTEGER PRIMARY KEY,
  sold_on   TEXT NOT NULL,   -- day the ticket was sold, 'YYYY-MM-DD'; several tickets can share a day
  price     REAL NOT NULL    -- pounds paid for this ticket
);
