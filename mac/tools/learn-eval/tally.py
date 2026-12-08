import json, collections, statistics as st, sys
cells = []
for f in sys.argv[1:]:  # the Workflow tasks' output files
    cells += json.load(open(f))['result']
crit = ['ownership','understanding','hinting','correctness','clarity','adaptation','style','board','outcome','overall']
rows = []  # one per (session, judge)
meta = {}
for c in cells:
    for s in c['sessions']: meta[s['id']] = s
    n = len(c['sessions'])
    for j in c['judgments']:
        for sc in j['scores']:
            p, persona, arm, model = sc['id'].split('-')
            rows.append(dict(cell=c['cell'], id=sc['id'], problem=p, persona=persona, arm=arm, model=model, n=n, rankfrac=(sc['rank']-1)/(n-1), **{k: sc[k] for k in crit}))
def table(key, flt=lambda r: True, cs=('overall','ownership','understanding','hinting','correctness','adaptation','style','board','outcome')):
    g = collections.defaultdict(list)
    for r in rows:
        if flt(r): g[key(r)].append(r)
    print(f"{'group':28s} n  " + ' '.join(f'{c[:6]:>6s}' for c in cs) + '  rank%')
    for k in sorted(g):
        v = g[k]
        print(f"{str(k):28s} {len(v):2d} " + ' '.join(f'{st.mean(r[c] for r in v):6.2f}' for c in cs) + f"  {100*st.mean(r['rankfrac'] for r in v):4.0f}")
    print()
print('== MODEL, all sessions'); table(lambda r: r['model'])
print('== MODEL x persona'); table(lambda r: (r['model'], r['persona']))
print('== ARM (struggling)'); table(lambda r: r['arm'], lambda r: r['persona']=='s')
print('== ARM x MODEL (struggling)'); table(lambda r: (r['arm'], r['model']), lambda r: r['persona']=='s')
print('== PROBLEM x MODEL'); table(lambda r: (r['problem'], r['model']))
print('== per session overall (j1, j2), metrics')
by = collections.defaultdict(list)
for r in rows: by[r['id']].append(r['overall'])
for i in sorted(by):
    m = meta[i]
    print(f"{i:28s} {by[i]}  words {m['meanWords']:5.1f} boards {m['boards']:2d} final {m['finalRun']} stage {m['finalStage']}")
# pairwise model wins within same cell+arm, per judge
print('\n== Haiku vs Sonnet, same problem/learner/method, per judge (overall)')
w = collections.Counter()
for c in cells:
    for j in c['judgments']:
        sc = {s['id']: s for s in j['scores']}
        for i, s in sc.items():
            if i.endswith('-haiku'):
                o = sc.get(i[:-5] + 'sonnet')
                if o: w['sonnet' if o['overall']>s['overall'] else 'haiku' if s['overall']>o['overall'] else 'tie'] += 1
print(w)
