#!/bin/zsh
# capture.sh <label> <problem-or-dossier-path>
X=${LEARN_EVAL_DIR:?set LEARN_EVAL_DIR to a scratch directory}
REPO=$(cd "$(dirname "$0")/../.." && pwd)
mkdir -p $X/prompts; cd $X; rm -rf cap-$1 run-$1
python3 -I $REPO/tools/learn-eval/capture.py 18932 $X/cap-$1 > /dev/null 2>&1 & PID=$!
sleep 1
if [[ -f $2 ]]; then SRC=(--dossier $2); else SRC=(--problem $2); fi
$REPO/.build/debug/opengrind simulate --learn $SRC --persona struggling --data-dir $X/data --provider custom --local-url http://127.0.0.1:18932/v1 --local-model fake --candidate-provider custom --candidate-model fake --thinker off --no-report --no-run --typed --max-moves 2 --quiet --out $X/run-$1 > /dev/null 2>&1
kill $PID
python3 -I -c "
import json,sys
t=json.load(open('$X/cap-$1/000-talker.json')); l=json.load(open('$X/cap-$1/001-learner.json'))
open('$X/prompts/teacher-$1.txt','w').write([m['content'] for m in t['messages'] if m['role']=='system'][0])
open('$X/prompts/learner-$1.txt','w').write([m['content'] for m in l['messages'] if m['role']=='system'][0])
open('$X/prompts/firststate-$1.txt','w').write([m['content'] for m in t['messages'] if m['role']=='user'][0])
print('$1', len(open('$X/prompts/teacher-$1.txt').read()))
"
