#!/bin/bash
# Makes the two files the proof needs from a packed catalog.db:
#   user.db         question statuses (about 1 in 3 solved or tried), attached by the query
#   catalog-10k.db  the same catalog padded with copies up to 10,000 questions
# Usage: make-data.sh <catalog.db> <out-folder>
set -euo pipefail
src=$1; out=$2; mkdir -p "$out"
cp "$src" "$out/catalog.db"
rm -f "$out/user.db" "$out/catalog-10k.db"
sqlite3 "$out/user.db" "CREATE TABLE status(rid INTEGER PRIMARY KEY, status INT) WITHOUT ROWID;"
sqlite3 "$out/catalog.db" "ATTACH '$out/user.db' AS u;
 INSERT INTO u.status SELECT rid, 1 + (rid % 2) FROM question WHERE rid % 3 = 0;"
cp "$out/catalog.db" "$out/catalog-10k.db"
sqlite3 "$out/catalog-10k.db" "
 INSERT INTO question(rid,id,category,track,topic,title,summary,known_as,difficulty,answer,status,modes)
  SELECT q.rid+100000*m.c, q.id||'-'||m.c, category,track,topic,title||' '||m.c,summary,known_as,difficulty,answer,status,modes
  FROM question q JOIN (SELECT 1 c UNION SELECT 2 c) m WHERE (SELECT count(*) FROM question WHERE rid<=q.rid)+ (m.c-1)*4551 <= 5449;
 INSERT INTO q_stats SELECT s.rid+100000*m.c,n_all,n_90d,n_6mo,n_12mo,companies,last_on,score,months
  FROM q_stats s JOIN (SELECT 1 c UNION SELECT 2 c) m WHERE EXISTS(SELECT 1 FROM question WHERE rid=s.rid+100000*m.c);
 INSERT INTO qc SELECT cid,rid+100000*m.c,n_all,n_6mo,n_12mo,last_on,base,score
  FROM qc JOIN (SELECT 1 c UNION SELECT 2 c) m WHERE EXISTS(SELECT 1 FROM question WHERE rid=qc.rid+100000*m.c);
"
sqlite3 "$out/catalog-10k.db" "ATTACH '$out/user.db' AS u;
 INSERT OR IGNORE INTO u.status SELECT rid, 1+(rid%2) FROM question WHERE rid>100000 AND rid%3=0;
 SELECT count(*) FROM question;"
