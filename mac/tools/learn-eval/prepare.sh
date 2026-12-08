#!/bin/zsh
# prepare.sh <problem-id>...: renders every prompt the workflow reads into $LEARN_EVAL_DIR/prompts.
# Teaching notes for the "notes" method are read from $LEARN_EVAL_DIR/teaching-<id>.json when present.
set -e
X=${LEARN_EVAL_DIR:?set LEARN_EVAL_DIR to a scratch directory}
HERE=$(cd "$(dirname "$0")" && pwd); REPO=$(cd "$HERE/../.." && pwd)
mkdir -p $X/prompts $X/dossiers $X/runs $X/transcripts
for p in "$@"; do
  $HERE/capture.sh $p $p
  if [[ -f $X/teaching-$p.json ]]; then
    python3 -I -c "
import json
d=json.load(open('$REPO/Sources/OpenGrindDossier/Resources/Problems/$p.json'))
d['teaching']=json.load(open('$X/teaching-$p.json'))
json.dump(d,open('$X/dossiers/$p.json','w'),indent=1)"
    $HERE/capture.sh $p-notes $X/dossiers/$p.json
  fi
  python3 -I $HERE/make_explain.py $X/prompts/teacher-$p.txt $X/prompts/teacher-$p-explain.txt
  python3 -I - <<PY
import json
X, p = '$X', '$p'
S = 'A struggling candidate. Take a while to understand the problem, get stuck on the approach, need hints and use them slowly, write code with several bugs, and run out of time before everything passes. Be honest about being stuck ("I\'m not sure how to avoid the nested loop").'
A = 'An average candidate. Start with a brute-force idea, need a probing question or a hint to see the better approach, write mostly-working code with one or two real bugs (an off-by-one, a missed edge case) and fix them when tests or the interviewer point at them.'
s = open(f'{X}/prompts/learner-{p}.txt').read(); assert s.count(S) == 1, 'the struggling persona text changed'
open(f'{X}/prompts/learner-{p}-struggling.txt', 'w').write(s)
open(f'{X}/prompts/learner-{p}-average.txt', 'w').write(s.replace(S, A))
d = json.load(open(f'$REPO/Sources/OpenGrindDossier/Resources/Problems/{p}.json'))
l = json.load(open(f'{X}/cap-{p}/001-learner.json'))
u = [m['content'] for m in l['messages'] if m['role'] == 'user'][0]
ts = [t for t in d['tests'] if len(json.dumps(t['args'])) < 600][:14]
json.dump({'function': d['signature']['function']['name'], 'starter': u.split('Your editor right now:\n', 1)[1],
           'tests': [{'args': t['args'], 'expected': t['expected']} for t in ts]}, open(f'{X}/prompts/tests-{p}.json', 'w'))
PY
done
