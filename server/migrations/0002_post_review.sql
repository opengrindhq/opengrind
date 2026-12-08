-- When the review last read a post. A flag made after this time brings it back to the review.
ALTER TABLE posts ADD COLUMN reviewed_at TEXT;
