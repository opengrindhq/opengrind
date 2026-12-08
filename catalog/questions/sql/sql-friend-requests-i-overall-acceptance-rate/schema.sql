CREATE TABLE buddy_requests (
  request_id  INTEGER PRIMARY KEY,
  sender_id   INTEGER NOT NULL,   -- rider who asked
  receiver_id INTEGER NOT NULL,   -- rider who was asked
  sent_on     TEXT NOT NULL       -- 'YYYY-MM-DD'
);
CREATE TABLE buddy_acceptances (
  accept_id   INTEGER PRIMARY KEY,
  sender_id   INTEGER NOT NULL,   -- rider who asked
  receiver_id INTEGER NOT NULL,   -- rider who accepted
  accepted_on TEXT NOT NULL       -- 'YYYY-MM-DD'
);
