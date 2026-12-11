"""Draws a system design solution's figures from their data. Pure: data in, HTML and SVG out.

Everything is themed through class names the reading page's CSS colours, so one file serves light and dark, and a change
of style is a change here and a rebuild, never an edit to each question. A figure drawn this way cannot have an overlap
that the checker has not seen: `graph_layout` returns what it placed, and `layout_problems` looks at it.
"""
import math
from html import escape as _escape


def esc(text):
    return _escape(str(text), quote=True)


def _n(v):
    return str(int(v)) if float(v).is_integer() else f"{v:.1f}"


def _wrap(text, chars):
    lines, line = [], ""
    for word in str(text).split():
        if not line:
            line = word
        elif len(line) + 1 + len(word) <= chars:
            line += " " + word
        else:
            lines.append(line)
            line = word
    return lines + ([line] if line else [])


def fitted_box(nodes, box):
    """The box size for a graph, taller when a label wraps to more lines than the box holds: as `component` wraps it, 14 points
    a line. Without it a label of three or four lines ran over the top and bottom of its box."""
    w, h = box
    need = h
    for node in nodes:
        kind = node.get("kind", "service")
        room = w * 0.62 if kind == "decision" else w - 32 if kind == "queue" else w - 14
        lines = len(_wrap(node.get("label", node.get("id", "")), max(6, int(room / 6.8))))
        need = max(need, lines * 14 + 14 + (7 if kind in ("database", "storage") else 0))
    return (w, need)


def label_width(text):
    return len(str(text)) * 6 + 12


# Shapes


def component(node, x, y, w, h):
    """A box whose shape says what it is: a cylinder keeps data, stripes queue it, a shadow means many, dashes mean outside."""
    kind, tone = node.get("kind", "service"), node.get("tone")
    tone_class = f" t-{tone}" if tone else ""
    plain = f'x="{_n(x)}" y="{_n(y)}" width="{_n(w)}" height="{_n(h)}" rx="8"'
    top, height, room, centre = y, h, w - 14, x + w / 2
    if kind in ("database", "storage"):
        cap = 7
        shape = (f'<path class="box store{tone_class}" d="M{_n(x)} {_n(y + cap)} a{_n(w / 2)} {cap} 0 0 1 {_n(w)} 0 v{_n(h - 2 * cap)} a{_n(w / 2)} {cap} 0 0 1 {_n(-w)} 0 Z"/>'
                 f'<path class="rim" d="M{_n(x)} {_n(y + cap)} a{_n(w / 2)} {cap} 0 0 0 {_n(w)} 0"/>')
        top, height = y + cap, h - cap
    elif kind == "queue":
        shape = f'<rect class="box queue{tone_class}" {plain}/>'
        for i in range(3):
            lx = x + w - 10 - i * 6
            shape += f'<line class="rim" x1="{_n(lx)}" y1="{_n(y + 1)}" x2="{_n(lx)}" y2="{_n(y + h - 1)}"/>'
        room, centre = w - 32, x + (w - 26) / 2
    elif kind == "worker":
        shape = (f'<rect class="box back{tone_class}" x="{_n(x + 4)}" y="{_n(y - 3)}" width="{_n(w)}" height="{_n(h)}" rx="8"/>'
                 f'<rect class="box{tone_class}" {plain}/>')
    elif kind == "external":
        shape = f'<rect class="box outside{tone_class}" {plain}/>'
    elif kind == "client":
        shape = f'<rect class="box client{tone_class}" {plain}/>'
    elif kind in ("cache", "search"):
        shape = f'<rect class="box fast{tone_class}" {plain}/>'
    elif kind == "decision":
        cx, cy = x + w / 2, y + h / 2
        shape = f'<polygon class="box decision{tone_class}" points="{_n(cx)},{_n(y)} {_n(x + w)},{_n(cy)} {_n(cx)},{_n(y + h)} {_n(x)},{_n(cy)}"/>'
        room = w * 0.62
    elif kind == "state":
        shape = f'<rect class="box state{tone_class}" x="{_n(x)}" y="{_n(y)}" width="{_n(w)}" height="{_n(h)}" rx="{_n(h / 2)}"/>'
    elif kind == "end":
        shape = f'<rect class="box end{tone_class}" x="{_n(x)}" y="{_n(y)}" width="{_n(w)}" height="{_n(h)}" rx="{_n(h / 2)}"/>'
    else:
        shape = f'<rect class="box{tone_class}" {plain}/>'
    lines = _wrap(node["label"], max(6, int(room / 6.8)))
    first = top + height / 2 - (len(lines) - 1) * 7 + 4
    for i, line in enumerate(lines):
        shape += f'<text class="name" x="{_n(centre)}" y="{_n(first + i * 14)}">{esc(line)}</text>'
    title = f'<title>{esc(node["label"])}: {esc(node["note"])}</title>' if node.get("note") else ""
    return f"<g>{title}{shape}</g>"


def _arrow_head(tip, d, cls="head"):
    bx, by = tip[0] - d[0] * 8, tip[1] - d[1] * 8
    sx, sy = -d[1] * 4, d[0] * 4
    return f'<polygon class="{cls}" points="{_n(tip[0])},{_n(tip[1])} {_n(bx + sx)},{_n(by + sy)} {_n(bx - sx)},{_n(by - sy)}"/>'


def _svg(width, height, body, label, cls="sd"):
    return f'<svg class="{cls}" viewBox="0 0 {_n(width)} {_n(height)}" style="max-width:{_n(width)}px;min-width:{_n(width * 0.86)}px" role="img" aria-label="{esc(label)}">{body}</svg>'


# A graph, in layers


def graph_layout(nodes, edges, across=False, box=(138, 50), gap=44):
    """Layers along the page, so a request reads in one direction, with right-angled connectors. A link longer than one
    layer passes a spacer in each layer it crosses, so it goes round the boxes. A link that goes back is drawn back; across
    the page it runs on a rail under the boxes, as a loop does in a flowchart. A decision is left and entered at its points."""
    ids = [n["id"] for n in nodes]
    kinds = [n.get("kind") for n in nodes]
    index = {i: k for k, i in enumerate(ids)}
    links = [(index[e["from"]], index[e["to"]], e) for e in edges if e["from"] in index and e["to"] in index and e["from"] != e["to"]]
    n = len(ids)
    out = [[] for _ in range(n)]
    indegree = [0] * n
    for k, (a, b, _) in enumerate(links):
        out[a].append(k)
        indegree[b] += 1
    state, back = [0] * n, [False] * len(links)

    def visit(u):
        state[u] = 1
        for k in out[u]:
            v = links[k][1]
            if state[v] == 1:
                back[k] = True
            elif state[v] == 0:
                visit(v)
        state[u] = 2

    for u in [u for u in range(n) if indegree[u] == 0] + list(range(n)):
        if state[u] == 0:
            visit(u)
    down = [(links[k][1], links[k][0], k) if back[k] else (links[k][0], links[k][1], k) for k in range(len(links))]

    layer, waiting = [0] * n, [0] * n
    for a, b, _ in down:
        waiting[b] += 1
    ready = [u for u in range(n) if waiting[u] == 0]
    for u in ready:
        for a, b, _ in down:
            if a == u:
                layer[b] = max(layer[b], layer[u] + 1)
                waiting[b] -= 1
                if waiting[b] == 0:
                    ready.append(b)
    for u in range(n):
        if not any(b == u for _, b, _ in down):
            below = [layer[b] for a, b, _ in down if a == u]
            if below:
                layer[u] = min(below) - 1

    v_layer, dummy, chains, chain_link, rails = list(layer), [False] * n, [], [], []
    for a, b, link in down:
        if across and back[link]:
            rails.append((a, b, link))
            continue
        chain = [a]
        for l in range(layer[a] + 1, layer[b]):
            v_layer.append(l)
            dummy.append(True)
            chain.append(len(v_layer) - 1)
        chains.append(chain + [b])
        chain_link.append(link)
    vertices = len(v_layer)
    up, under, segments = [[] for _ in range(vertices)], [[] for _ in range(vertices)], []
    for chain in chains:
        for u, v in zip(chain, chain[1:]):
            segments.append((u, v))
            up[v].append(u)
            under[u].append(v)
    layers = max(v_layer, default=0) + 1
    rows = [[v for v in range(vertices) if v_layer[v] == l] for l in range(layers)]

    def positions(rs):
        p = [0] * vertices
        for r in rs:
            for i, v in enumerate(r):
                p[v] = i
        return p

    def crossings(rs):
        p, count = positions(rs), 0
        for i, s in enumerate(segments):
            for t in segments[i + 1:]:
                if v_layer[s[0]] == v_layer[t[0]] and (p[s[0]] - p[t[0]]) * (p[s[1]] - p[t[1]]) < 0:
                    count += 1
        return count

    def reorder(rs, l, near):
        p = positions(rs)
        key = lambda v: sum(p[x] for x in near[v]) / len(near[v]) if near[v] else p[v]
        rs[l].sort(key=lambda v: (key(v), p[v]))

    best, best_count = [list(r) for r in rows], crossings(rows)
    for _ in range(8):
        for sweep in (range(1, layers), range(layers - 2, -1, -1)):
            for l in sweep:
                reorder(rows, l, up if sweep.step > 0 else under)
            c = crossings(rows)
            if c < best_count:
                best, best_count = [list(r) for r in rows], c
    rows = best

    main_size, cross_size = (box[0], box[1]) if across else (box[1], box[0])
    flowchart = "decision" in kinds
    width = [cross_size if not dummy[v] or flowchart else 18 for v in range(vertices)]
    sep = lambda a, b: (width[a] + width[b]) / 2 + (40 if flowchart else (12 if dummy[a] or dummy[b] else (26 if across else 30)))
    c = [0.0] * vertices

    def pack(row, desired):
        if not row:
            return
        fwd, bwd = list(desired), list(desired)
        for i in range(1, len(row)):
            fwd[i] = max(desired[i], fwd[i - 1] + sep(row[i - 1], row[i]))
        for i in range(len(row) - 2, -1, -1):
            bwd[i] = min(desired[i], bwd[i + 1] - sep(row[i], row[i + 1]))
        for i, v in enumerate(row):
            c[v] = (fwd[i] + bwd[i]) / 2

    for r in rows:
        pack(r, [0.0] * len(r))
    mean = lambda vs, v: sum(c[x] for x in vs) / len(vs) if vs else c[v]
    for _ in range(4):
        for l in range(1, layers):
            pack(rows[l], [mean(up[v], v) for v in rows[l]])
        for l in range(layers - 2, -1, -1):
            pack(rows[l], [mean(under[v], v) for v in rows[l]])
    for l in range(1, layers):
        pack(rows[l], [mean(up[v], v) for v in rows[l]])

    margin = 14
    low = min((c[v] - width[v] / 2 for v in range(vertices)), default=0)
    high = max((c[v] + width[v] / 2 for v in range(vertices)), default=0)
    for v in range(vertices):
        c[v] += margin - low
    is_decision = lambda v: v < n and kinds[v] == "decision"

    leaving, entering = [[] for _ in range(n)], [[] for _ in range(n)]
    for k, chain in enumerate(chains):
        leaving[chain[0]].append(k)
        entering[chain[-1]].append(k)
    port_out, port_in = [0.0] * len(chains), [0.0] * len(chains)
    exit_side = [0] * len(chains)

    def spread(items, v, other, ports):
        items = sorted(items, key=lambda k: (other(k), k))
        step = min(24, (cross_size - 28) / (len(items) - 1)) if len(items) > 1 else 0
        for i, k in enumerate(items):
            ports[k] = c[v] + (i - (len(items) - 1) / 2) * step

    for v in range(n):
        if is_decision(v):
            for k in entering[v] + leaving[v]:
                port_in[k] = c[v] if k in entering[v] else port_in[k]
                port_out[k] = c[v] if k in leaving[v] else port_out[k]
            if len(leaving[v]) > 1:
                used = set()
                for k in sorted(leaving[v], key=lambda k: abs(c[chains[k][1]] - c[v])):
                    d = c[chains[k][1]] - c[v]
                    side = -1 if d < 0 else 1
                    if abs(d) >= cross_size / 2 + 6 and side not in used:
                        exit_side[k] = side
                        used.add(side)
        else:
            spread(leaving[v], v, lambda k: c[chains[k][1]], port_out)
            spread(entering[v], v, lambda k: c[chains[k][-2]], port_in)
    for k, chain in enumerate(chains):
        # No tiny jog: a link that can run straight does.
        if len(chain) == 2 and abs(port_out[k] - port_in[k]) < 9 and not is_decision(chain[0]) and not is_decision(chain[1]):
            port_in[k] = port_out[k]

    # Right-angled runs in one gap take separate tracks, so they never lie on top of each other.
    runs = [[] for _ in range(max(layers - 1, 0))]
    for k, chain in enumerate(chains):
        here = port_out[k]
        for i, (u, v) in enumerate(zip(chain, chain[1:])):
            there = port_in[k] if i == len(chain) - 2 else c[v]
            if i == 0 and exit_side[k]:
                here = there
                continue
            if abs(there - here) >= 2:
                runs[v_layer[u]].append((min(here, there), max(here, there), k, i))
            here = there
    tracks, track_counts = {}, []
    for g, group in enumerate(runs):
        ends = []
        for lo, hi, k, i in sorted(group):
            for t, end in enumerate(ends):
                if end + 12 < lo:
                    ends[t] = hi
                    tracks[(k, i)] = t
                    break
            else:
                ends.append(hi)
                tracks[(k, i)] = len(ends) - 1
        track_counts.append(max(len(ends), 1))

    gaps = []
    for g in range(max(layers - 1, 0)):
        labelled = [links[chain_link[k]][2].get("label") for k, ch in enumerate(chains) if v_layer[ch[0]] == g and links[chain_link[k]][2].get("label")]
        extra = 10 * (track_counts[g] - 1)
        if across:
            gaps.append(max([gap] + [label_width(t) + 30 for t in labelled]) + extra)
        else:
            gaps.append((gap + 22 if labelled else gap) + extra)
    centres = [margin + main_size / 2]
    for g in gaps:
        centres.append(centres[-1] + main_size + g)
    total_main = centres[-1] + main_size / 2 + margin
    rail_base = high - low + margin * 2 - margin + 10
    total_cross = high - low + 2 * margin + (len(rails) * 30 + 8 if rails else 0)

    def place(cross, main):
        return (main, cross) if across else (cross, main)

    def track_at(k, i, g):
        return centres[g] + main_size / 2 + gaps[g] / 2 + (tracks[(k, i)] - (track_counts[g] - 1) / 2) * 10

    boxes = {}
    for i in range(n):
        x, y = place(c[i], centres[v_layer[i]])
        boxes[ids[i]] = (x - box[0] / 2, y - box[1] / 2, box[0], box[1])

    routes = []
    for k, chain in enumerate(chains):
        link = chain_link[k]
        edge = links[link][2]
        start = chain[0]
        if exit_side[k]:
            first_there = port_in[k] if len(chain) == 2 else c[chain[1]]
            pts = [(c[start] + exit_side[k] * cross_size / 2, centres[v_layer[start]]), (first_there, centres[v_layer[start]])]
            here = first_there
        else:
            pts = [(port_out[k], centres[v_layer[start]] + main_size / 2)]
            here = port_out[k]
        for i, (u, v) in enumerate(zip(chain, chain[1:])):
            there = port_in[k] if i == len(chain) - 2 else c[v]
            if (k, i) in tracks:
                t = track_at(k, i, v_layer[u])
                pts += [(here, t), (there, t)]
            pts.append((there, centres[v_layer[v]] - main_size / 2))
            if i < len(chain) - 2:
                pts.append((there, centres[v_layer[v]] + main_size / 2))
            here = there
        final = [place(a, b) for a, b in pts]
        routes.append({"from": ids[links[link][0]], "to": ids[links[link][1]], "label": edge.get("label"), "async": bool(edge.get("async")), "tone": edge.get("tone"),
                       "points": list(reversed(final)) if back[link] else final, "label_at": None, "back": back[link]})
    # A box with another under it in its layer can't drop to the rail through that box: its link leaves by the side
    # near its lower corner and goes down in the gap beside the layer, each such link in a lane of its own.
    def blocked(v):
        return any(not dummy[u] and v_layer[u] == v_layer[v] and c[u] > c[v] for u in range(vertices))
    lanes_out, lanes_in = {}, {}
    if any(blocked(b) for a, b, _ in rails):
        # The lower box takes the inner lane and the inner rail, so no link crosses another on its way down.
        rails.sort(key=lambda r: (-v_layer[r[1]], -c[r[1]]))
    for i, (a, b, link) in enumerate(rails):
        # In `down`, a back link is turned round: it really goes from b to a.
        edge = links[link][2]
        rail = rail_base + 12 + i * 30
        src, tgt = b, a
        corner = cross_size / 2 - 7
        if blocked(src):
            j = lanes_out[v_layer[src]] = lanes_out.get(v_layer[src], -1) + 1
            lane = centres[v_layer[src]] + main_size / 2 + 14 + j * 10
            pts = [(c[src] + corner, centres[v_layer[src]] + main_size / 2), (c[src] + corner, lane), (rail, lane)]
        else:
            pts = [(c[src] + cross_size / 2, centres[v_layer[src]]), (rail, centres[v_layer[src]])]
        if blocked(tgt):
            j = lanes_in[v_layer[tgt]] = lanes_in.get(v_layer[tgt], -1) + 1
            lane = centres[v_layer[tgt]] - main_size / 2 - 14 - j * 10
            pts += [(rail, lane), (c[tgt] + corner, lane), (c[tgt] + corner, centres[v_layer[tgt]] - main_size / 2)]
        else:
            pts += [(rail, centres[v_layer[tgt]]), (c[tgt] + cross_size / 2, centres[v_layer[tgt]])]
        routes.append({"from": ids[src], "to": ids[tgt], "label": edge.get("label"), "async": bool(edge.get("async")), "tone": edge.get("tone"),
                       "points": [place(p, q) for p, q in pts], "label_at": None, "back": True})

    place_labels(routes, boxes)
    size = place(total_cross, total_main)
    return {"boxes": boxes, "routes": routes, "size": size, "across": across}


def place_labels(routes, boxes, obstacles=()):
    """A label sits on its own line, on the longest stretch with room for it, so it can't be read as another line's. A
    route whose `label_at` is already set keeps it, and is in the way of the others."""
    placed = [(b[0] - 3, b[1] - 3, b[2] + 6, b[3] + 6) for b in boxes.values()] + list(obstacles)
    placed += [(r["label_at"][0] - label_width(r["label"]) / 2, r["label_at"][1] - 8.5, label_width(r["label"]), 17) for r in routes if r.get("label") and r.get("label_at")]
    all_segments = [(j, s) for j, r in enumerate(routes) for s in zip(r.get("points") or [], (r.get("points") or [])[1:])]
    for j, route in enumerate(routes):
        if not route["label"] or route.get("label_at") or not route.get("points"):
            continue
        w, h = label_width(route["label"]), 17
        stretches = sorted(zip(route["points"], route["points"][1:]), key=lambda s: -(abs(s[0][0] - s[1][0]) + abs(s[0][1] - s[1][1])))
        def fits(s):
            return abs(s[0][0] - s[1][0]) >= w + 10 or abs(s[0][1] - s[1][1]) >= h + 12
        candidates = []
        for s in [x for x in stretches if fits(x)] + [x for x in stretches if not fits(x)]:
            for t in (0.5, 0.35, 0.65, 0.2, 0.8):
                candidates.append((s[0][0] + (s[1][0] - s[0][0]) * t, s[0][1] + (s[1][1] - s[0][1]) * t))
        chosen = None
        for strict in (True, False):
            for x, y in candidates:
                rect = (x - w / 2, y - h / 2, w, h)
                if any(_hit(rect, r) for r in placed):
                    continue
                if strict and any(i != j and _segment_hits(s, rect) for i, s in all_segments):
                    continue
                chosen = (x, y)
                break
            if chosen:
                break
        route["label_at"] = chosen or candidates[0]
        placed.append((route["label_at"][0] - w / 2, route["label_at"][1] - h / 2, w, h))


def _hit(a, b):
    return a[0] < b[0] + b[2] and b[0] < a[0] + a[2] and a[1] < b[1] + b[3] and b[1] < a[1] + a[3]


def _segment_hits(segment, rect):
    (x1, y1), (x2, y2) = segment
    return _hit((min(x1, x2) - 1, min(y1, y2) - 1, abs(x2 - x1) + 2, abs(y2 - y1) + 2), rect)


def layout_problems(layout):
    """What a person would call broken: boxes on boxes, a line through a box, a label on a box, a label on a label."""
    problems, boxes = [], list(layout["boxes"].items())
    for r in layout["routes"]:
        for seg in zip(r.get("points") or [], (r.get("points") or [])[1:]):
            for name, rb in boxes:
                if name not in (r["from"], r["to"]) and _segment_hits(seg, (rb[0] + 2, rb[1] + 2, rb[2] - 4, rb[3] - 4)):
                    problems.append(f"the line from {r['from']} to {r['to']} runs through {name}")
    for i, (a, ra) in enumerate(boxes):
        for b, rb in boxes[i + 1:]:
            if _hit(ra, rb):
                problems.append(f"{a} overlaps {b}")
    labels = [(r["label"], (r["label_at"][0] - label_width(r["label"]) / 2, r["label_at"][1] - 8.5, label_width(r["label"]), 17)) for r in layout["routes"] if r["label_at"]]
    for i, (t, rect) in enumerate(labels):
        for name, rb in boxes:
            if _hit(rect, rb):
                problems.append(f"label '{t}' covers {name}")
        for u, other in labels[i + 1:]:
            if _hit(rect, other):
                problems.append(f"label '{t}' covers label '{u}'")
    return problems


def _rounded(points, radius=7):
    """A right-angled line with its corners eased."""
    path = f"M{_n(points[0][0])} {_n(points[0][1])}"
    for i in range(1, len(points) - 1):
        p, q, r = points[i - 1], points[i], points[i + 1]
        d1 = abs(q[0] - p[0]) + abs(q[1] - p[1])
        d2 = abs(r[0] - q[0]) + abs(r[1] - q[1])
        if d1 < 0.5 or d2 < 0.5:
            continue
        rad = min(radius, d1 / 2, d2 / 2)
        a = (q[0] - (q[0] - p[0]) / d1 * rad, q[1] - (q[1] - p[1]) / d1 * rad)
        b = (q[0] + (r[0] - q[0]) / d2 * rad, q[1] + (r[1] - q[1]) / d2 * rad)
        path += f" L{_n(a[0])} {_n(a[1])} Q{_n(q[0])} {_n(q[1])} {_n(b[0])} {_n(b[1])}"
    return path + f" L{_n(points[-1][0])} {_n(points[-1][1])}"


def graph_svg(layout, nodes, label):
    by_id = {n["id"]: n for n in nodes}
    lines, labels, shapes = "", "", ""
    for route in layout["routes"]:
        pts = route["points"]
        end, before = pts[-1], pts[-2]
        length = max(abs(end[0] - before[0]) + abs(end[1] - before[1]), 1)
        d = ((end[0] - before[0]) / length, (end[1] - before[1]) / length)
        tone = f" t-{route['tone']}" if route.get("tone") else ""
        lines += f'<path class="link{" async" if route["async"] else ""}{tone}" d="{_rounded(pts[:-1] + [(end[0] - d[0] * 6, end[1] - d[1] * 6)])}"/>'
        lines += _arrow_head(end, d, f"head{tone}")
        if route["label_at"]:
            x, y = route["label_at"]
            w = label_width(route["label"])
            labels += f'<rect class="tag" x="{_n(x - w / 2)}" y="{_n(y - 8.5)}" width="{_n(w)}" height="17" rx="4"/><text class="edge" x="{_n(x)}" y="{_n(y + 3.8)}">{esc(route["label"])}</text>'
    for node_id, (x, y, w, h) in layout["boxes"].items():
        shapes += component(by_id[node_id], x, y, w, h)
    return _svg(layout["size"][0], layout["size"][1], lines + shapes + labels, label)


# A sequence


def sequence_svg(actors, messages, label, min_bar=8, self_tail=0, pad=8, lift=0, clear_lives=False, entry_bar=True, foot=None):
    """A traditional sequence diagram: who is involved across the top, time going down, a dashed lifeline under each, an
    activation bar while one is busy. A call is a solid line with a filled head, a reply is dashed, and a message nobody
    waits for has an open head. Messages sharing a `group` sit in a frame, as an optional part of the sequence does.
    `min_bar` is the shortest activation bar, and `self_tail` how far a bar runs on past a call to itself that ends it.
    `pad` is the room at either side, `lift` raises every label off its line, `clear_lives` puts the label of a call
    that passes other lifelines in the widest gap it crosses instead of over them, and `entry_bar=False` leaves out the
    bar of the first actor when nobody calls it: it is busy for the whole figure, so its bar says nothing. `foot`, when
    given, ends the lifelines that far under the last message or bar, whichever is lower, rather than a row further on."""
    order = [a["id"] for a in actors]
    names = {a["id"]: _wrap(a["label"], 12) for a in actors}
    box_w = [max(84, max(len(l) for l in names[i]) * 6.6 + 22) for i in order]
    count = len(order)
    gaps = [(box_w[i] + box_w[i + 1]) / 2 + 16 for i in range(count - 1)]

    def text_of(m):
        number = f'{m["number"]}. ' if m.get("number") else ""
        return number + (m.get("label") or "")

    def width_of(m):
        return len(text_of(m)) * 6.25 + 12

    for m in messages:
        i = order.index(m["from"])
        j = order.index(m.get("to") or m["from"])
        if i == j:
            if i < count - 1:
                gaps[i] = max(gaps[i], width_of(m) + 40)
            continue
        lo, hi = min(i, j), max(i, j)
        need = width_of(m) + 22
        have = sum(gaps[lo:hi])
        if have < need:
            for g in range(lo, hi):
                gaps[g] += (need - have) / (hi - lo)
    left = box_w[0] / 2 + pad
    xs = {order[0]: left}
    for i in range(1, count):
        xs[order[i]] = xs[order[i - 1]] + gaps[i - 1]
    last_self = max((width_of(m) + 40 for m in messages if (m.get("to") or m["from"]) == m["from"] and m["from"] == order[-1]), default=0)
    width = xs[order[-1]] + max(box_w[-1] / 2 + pad, last_self + 8)
    header = 42

    # Rows.
    ys, y, current = [], header + 28, None
    for m in messages:
        group = m.get("group")
        if group != current:
            y += 26 if group else (10 if current else 0)
            current = group
        ys.append(y)
        y += 42 if (m.get("to") or m["from"]) == m["from"] else 34
    height = y + (12 if current else 0) - 6

    # Activation bars. A bar opens when one is called and closes when it replies. It also closes when its caller moves on
    # to something else without waiting (a write it does not need an answer to), and at its last part in the sequence.
    bars, opened, caller = [], {}, {}
    last_use = {}
    for i, m in enumerate(messages):
        last_use[m["from"]] = i
        last_use[m.get("to") or m["from"]] = i

    def close(who, at):
        if who in opened:
            bars.append((who, opened.pop(who), at))
            for other in [o for o, c in caller.items() if c == who and o in opened]:
                close(other, at)
            caller.pop(who, None)

    def open_bar(who, at, by=None):
        if who not in opened:
            opened[who] = at
            if by:
                caller[who] = by

    previous = None
    for i, (m, at) in enumerate(zip(messages, ys)):
        a, b = m["from"], m.get("to") or m["from"]
        open_bar(a, at - 8)
        if m.get("reply"):
            close(a, at + 2)
            open_bar(b, at)
        else:
            if previous is not None:
                for other in [o for o, c in caller.items() if c == a and o in opened and o != b]:
                    close(other, previous + 10)
            if a != b and not m.get("fail"):
                if m.get("async"):
                    bars.append((b, at, at + 16))
                else:
                    open_bar(b, at, by=a)
        previous = at
        for who in list(opened):
            if last_use.get(who) == i and not any(c == who and o in opened for o, c in caller.items()):
                close(who, at + 8 + (self_tail if a == b == who else 0))
    for who in list(opened):
        close(who, ys[-1] + 8)
    if foot is not None:
        last = ys[-1] + (8 if (messages[-1].get("to") or messages[-1]["from"]) == messages[-1]["from"] else 0)
        height = max([last, ys[-1] + (13 if current else 0)] + [max(bottom, top + min_bar) for _, top, bottom in bars]) + foot

    body, over = "", ""
    # Frames first, behind everything; their tabs go on top of the bars, at the end.
    i = 0
    while i < len(messages):
        group = messages[i].get("group")
        if not group:
            i += 1
            continue
        j = i
        while j + 1 < len(messages) and messages[j + 1].get("group") == group:
            j += 1
        touched = [xs[m["from"]] for m in messages[i:j + 1]] + [xs[m.get("to") or m["from"]] for m in messages[i:j + 1]]
        selfs = [xs[m["from"]] + width_of(m) + 40 for m in messages[i:j + 1] if (m.get("to") or m["from"]) == m["from"]]
        x0, x1 = min(touched) - 26, max(touched + selfs) + 22
        y0, y1 = ys[i] - 44, ys[j] + 13
        tab = 32
        body += f'<rect class="frame" x="{_n(x0)}" y="{_n(y0)}" width="{_n(x1 - x0)}" height="{_n(y1 - y0)}" rx="3"/>'
        guard = f"[{group}]"
        guard_w = len(guard) * 5.9 + 8
        over += f'<path class="frame-tab" d="M{_n(x0)} {_n(y0)} h{tab} v10 l-6 7 h{-(tab - 6)} Z"/><text class="frame-kind" x="{_n(x0 + 7)}" y="{_n(y0 + 12.5)}">opt</text>'
        over += f'<rect class="tag" x="{_n(x0 + tab + 3)}" y="{_n(y0 + 2)}" width="{_n(guard_w)}" height="15"/><text class="frame-guard" x="{_n(x0 + tab + 7)}" y="{_n(y0 + 13)}">{esc(guard)}</text>'
        i = j + 1
    for k, who in enumerate(order):
        body += f'<line class="life" x1="{_n(xs[who])}" y1="{header}" x2="{_n(xs[who])}" y2="{_n(height)}"/>'
    called = {m.get("to") for m in messages if not m.get("reply") and (m.get("to") or m["from"]) != m["from"]}
    no_bar = set() if entry_bar or order[0] in called else {order[0]}
    for who, top, bottom in bars:
        if who in no_bar:
            continue
        body += f'<rect class="bar-on" x="{_n(xs[who] - 4.5)}" y="{_n(top)}" width="9" height="{_n(max(bottom - top, min_bar))}" rx="1.5"/>'
    for m, at in zip(messages, ys):
        a, b = xs[m["from"]], xs[m.get("to") or m["from"]]
        tone = " t-bad" if m.get("fail") else (" t-good" if m.get("good") else "")
        text = text_of(m)
        if a == b:
            x = a + (0 if m["from"] in no_bar else 4.5)
            body += f'<path class="link{tone}" d="M{_n(x)} {_n(at - 8)} h24 v16 h-18"/>'
            body += _arrow_head((x, at + 8), (-1, 0), f"head{tone}")
            if text:
                w = width_of(m)
                body += f'<rect class="tag" x="{_n(x + 28)}" y="{_n(at - 9)}" width="{_n(w)}" height="17" rx="3"/>' + _message_text(m, x + 28 + w / 2, at + 4)
            continue
        d = 1 if b > a else -1
        start = a + d * (0 if m["from"] in no_bar else 4.5)
        tip = b - d * (0 if m.get("to") in no_bar else 4.5)
        if m.get("fail"):
            tip = a + (b - a) * 0.66
            body += f'<line class="link t-bad" x1="{_n(start)}" y1="{_n(at)}" x2="{_n(tip)}" y2="{_n(at)}"/>'
            body += f'<path class="cross" d="M{_n(tip - 5)} {_n(at - 5)} l10 10 m0 -10 l-10 10"/>'
        elif m.get("reply"):
            body += f'<line class="link reply{tone}" x1="{_n(start)}" y1="{_n(at)}" x2="{_n(tip - d)}" y2="{_n(at)}"/>'
            body += _open_head((tip, at), d, tone)
        elif m.get("async"):
            body += f'<line class="link{tone}" x1="{_n(start)}" y1="{_n(at)}" x2="{_n(tip - d)}" y2="{_n(at)}"/>'
            body += _open_head((tip, at), d, tone)
        else:
            body += f'<line class="link{tone}" x1="{_n(start)}" y1="{_n(at)}" x2="{_n(tip - d * 6)}" y2="{_n(at)}"/>'
            body += _arrow_head((tip, at), (d, 0), f"head{tone}")
        if text:
            mid = (a + b) / 2
            w = width_of(m)
            i, j = order.index(m["from"]), order.index(m.get("to") or m["from"])
            if clear_lives and abs(i - j) > 1:
                step = 1 if j > i else -1
                spans = [sorted((xs[order[k]], xs[order[k + step]])) for k in range(i, j, step)]
                room = [(hi - lo, (lo + hi) / 2) for lo, hi in spans if hi - lo - 18 >= w]
                if room:
                    mid = max(room, key=lambda r: r[0])[1]
            mid = min(max(mid, w / 2 + 1), width - w / 2 - 1)
            body += f'<rect class="tag" x="{_n(mid - w / 2)}" y="{_n(at - 19 - lift)}" width="{_n(w)}" height="15" rx="2"/>' + _message_text(m, mid, at - 8 - lift)
    body += over
    for k, who in enumerate(order):
        w = box_w[k]
        body += f'<rect class="actor" x="{_n(xs[who] - w / 2)}" y="2" width="{_n(w)}" height="{header - 2}" rx="5"/>'
        lines = names[who]
        first = 2 + (header - 2) / 2 - (len(lines) - 1) * 7 + 4.2
        for i, line in enumerate(lines):
            body += f'<text class="name" x="{_n(xs[who])}" y="{_n(first + i * 14)}">{esc(line)}</text>'
    return _svg(width, height, body, label)


def _message_text(m, x, y):
    number = f'<tspan class="seq">{m["number"]}.</tspan> ' if m.get("number") else ""
    return f'<text class="edge" x="{_n(x)}" y="{_n(y)}">{number}{esc(m.get("label") or "")}</text>'


def _open_head(tip, d, tone):
    return f'<path class="open-head{tone}" d="M{_n(tip[0] - d * 8)} {_n(tip[1] - 4.5)} L{_n(tip[0])} {_n(tip[1])} L{_n(tip[0] - d * 8)} {_n(tip[1] + 4.5)}"/>'


def flow_messages(flow):
    """A flow's messages, numbered as its list is."""
    return [{**m, "number": i + 1} for i, m in enumerate(flow["messages"])]


# HTML kinds


def cells_html(figure):
    """Strips of labelled cells: a number on its way to a code, blocks handed to servers, a log with a duplicate in it."""
    out = '<div class="strips">'
    for row in figure["rows"]:
        out += '<div class="strip">'
        if row.get("label"):
            out += f'<div class="strip-label">{esc(row["label"])}</div>'
        out += '<div class="strip-cells">'
        for cell in row["cells"]:
            tone = f" t-{cell['tone']}" if cell.get("tone") else ""
            sub = f'<small>{esc(cell["sub"])}</small>' if cell.get("sub") else ""
            out += f'<div class="cell{tone}"><span>{esc(cell["text"])}</span>{sub}</div>'
        out += "</div></div>"
        if row.get("then"):
            out += f'<div class="strip-then">{esc(row["then"])}</div>'
    return out + "</div>"


def bars_html(figure, values, texts):
    """Sizes to scale, from the computed estimates, so the picture is the sum."""
    top = max(values[b["value"]] for b in figure["bars"])
    out = '<div class="bars">'
    for bar in figure["bars"]:
        share = max(values[bar["value"]] / top * 100, 0.6)
        tone = f" t-{bar['tone']}" if bar.get("tone") else ""
        out += (f'<div class="bar-row"><div class="bar-label">{esc(bar["label"])}</div><div class="bar-track"><div class="bar{tone}" style="width:{share:.2f}%"></div></div>'
                f'<div class="bar-value">{esc(texts[bar["value"]])}</div></div>')
    return out + "</div>"


# Bands: spans along one axis (a chart's bands, figure.json), as the board lays them out: a band's name on the left, its
# spans on rows, a span on the first row where it meets no other, and the axis under every band.

BAND_WIDTH = 640


def nice_ticks(lo, hi, count):
    """About `count` steps of 1, 2 or 5 times a power of ten over [lo, hi]: (lo, hi, [values]), as the board's chart."""
    if hi == lo:
        hi = lo + 1
    raw = (hi - lo) / max(1, count)
    e = math.floor(math.log10(raw))
    m = raw / 10 ** e
    step = (1 if m <= 1 else 2 if m <= 2 else 5 if m <= 5 else 10) * 10 ** e
    first, last = math.floor(lo / step + 1e-9), math.ceil(hi / step - 1e-9)
    return first * step, last * step, [k * step for k in range(first, last + 1)]


def _tick_number(v):
    text = f"{v:.10f}".rstrip("0").rstrip(".")
    return "0" if text in ("-0", "") else text


def bands_layout(bands, kind="number", tick_text=None, axis_label=None, width=BAND_WIDTH):
    """Places every span. `bands` is [{label, tone, ends, spans: [{start, end, label, tone}]}], each end a number (seconds for
    a time axis) or None for an end that runs off the axis. `tick_text(v)` writes a number tick; a time axis is ticked at
    the times written, which each end carries as {"at": seconds, "text": written}. Returns a layout for bands_svg, whose
    "problems" say what can't be drawn readably."""
    at = lambda end: end["at"] if isinstance(end, dict) else end
    ends = [at(e) for b in bands for s in b["spans"] for e in (s["start"], s["end"]) if e is not None]
    lo, hi = (min(ends), max(ends)) if ends else (0, 1)
    if hi == lo:
        lo, hi = lo - 1, hi + 1
    char, gap, r = 6.3, 8, 5
    left = max([0] + [len(b.get("label") or "") * char for b in bands]) + 2 * gap
    plot = width - left - gap
    problems = []
    if kind == "time":
        values, seen = [], set()
        for b in bands:
            for s in b["spans"]:
                for e in (s["start"], s["end"]):
                    if isinstance(e, dict) and e["at"] not in seen:
                        seen.add(e["at"])
                        values.append((e["at"], e["text"]))
        values.sort()
        ticks = values
    else:
        tick_text = tick_text or _tick_number
        widest = max(len(tick_text(lo)), len(tick_text(hi))) * char + 4 * gap
        lo, hi, steps = nice_ticks(lo, hi, max(2, int(plot // widest)))
        ticks = [(v, tick_text(v)) for v in steps]
    x_of = lambda v: left + (v - lo) / (hi - lo) * plot
    laid, y = [], 0
    for b in bands:
        # As the board: a span sits on the first row it fits after (its bar and its words, with a gap); in a band whose
        # ends are half or open, a span that starts where the row's last one ended shares no point with it, so it goes
        # on that row too when its words keep clear, and parts laid end to end read as one bar.
        touching = (b.get("ends") or "closed") != "closed"
        rows, placed = [], []
        for s in b["spans"]:
            x0 = left if s["start"] is None else x_of(at(s["start"]))
            x1 = left + plot if s["end"] is None else x_of(at(s["end"]))
            words = s.get("label") or ""
            lw = len(words) * char
            if lw > plot:
                problems.append(f'the span "{words}" is wider than the axis; shorten it')
            mid = min(max((x0 + x1) / 2, left + lw / 2), left + plot - lw / 2)
            lo_x, hi_x = min(x0 - r, mid - lw / 2), max(x1 + r, mid + lw / 2)
            words_lo = mid - lw / 2 if words else math.inf
            start = None if s["start"] is None else at(s["start"])
            row = next((i for i, it in enumerate(rows) if it["right"] + gap <= lo_x
                        or (touching and start is not None and start == it["last_end"] and it["words"] + gap <= words_lo)), None)
            if row is None:
                rows.append({"right": -math.inf, "last_end": None, "words": -math.inf})
                row = len(rows) - 1
            rows[row] = {"right": hi_x, "last_end": None if s["end"] is None else at(s["end"]),
                         "words": mid + lw / 2 if words else rows[row]["words"]}
            placed.append({**s, "x0": x0, "x1": x1, "mid": mid, "row": row})
        # Where a span starts on its row at the value the one before it ended, that point is the later span's.
        for k, it in enumerate(placed):
            it["joined"] = it["end"] is not None and any(o["row"] == it["row"] and o["start"] is not None and at(o["start"]) == at(it["end"])
                                                         for o in placed[k + 1:])
        laid.append({**b, "top": y, "rows": max(1, len(rows)), "spans": placed})
        y += max(1, len(rows)) * 34 + 10
    # A time axis's ticks are thinned so no two names meet, keeping the first.
    shown, right = [], -math.inf
    for v, text in ticks:
        x, w = x_of(v), len(text) * char
        if x - w / 2 >= right + gap and left - gap <= x <= left + plot + gap:
            shown.append((x, text))
            right = x + w / 2
    return {"bands": laid, "ticks": shown, "axis_y": y, "left": left, "plot": plot, "width": width,
            "height": y + 26 + (20 if axis_label else 0), "axis_label": axis_label, "problems": problems}


def bands_svg(layout, label):
    """A bands chart as a drawing: names, spans as bars, words above them, and the axis with its ticks under every band."""
    left, plot, axis_y = layout["left"], layout["plot"], layout["axis_y"]
    body = ""
    for x, _ in layout["ticks"]:
        body += f'<path class="life" d="M{_n(x)} 0 L{_n(x)} {_n(axis_y)}"/>'
    for band in layout["bands"]:
        if band.get("label"):
            body += (f'<text class="name" x="{_n(left - 10)}" y="{_n(band["top"] + 27)}" '
                     f'style="text-anchor:end;font-weight:500">{esc(band["label"])}</text>')
        held = {"closed": (True, True), "open": (False, False), "half": (True, False)}.get(band.get("ends") or "closed")
        for s in band["spans"]:
            tone = s.get("tone") or band.get("tone")
            # A span is a tint of its tone's colour, edged in it (the page's colours, so light and dark both hold); a span
            # with no tone is grey, and a muted one fainter.
            colour = {"good": "--good", "bad": "--bad", "accent": "--accent"}.get(tone, "--ink3")
            cls = "box"
            plain = f' style="fill:var({colour});fill-opacity:{0.18 if tone == "muted" else 0.35};stroke:var({colour})"'
            mid_y = band["top"] + s["row"] * 34 + 22
            if s.get("label"):
                body += f'<text class="edge" x="{_n(s["mid"])}" y="{_n(mid_y - 11)}">{esc(s["label"])}</text>'
            if s["start"] is not None and s["end"] is not None and s["x0"] == s["x1"]:
                body += f'<circle class="{cls}"{plain} cx="{_n(s["x0"])}" cy="{_n(mid_y)}" r="6"/>'
                continue
            body += f'<rect class="{cls}"{plain} x="{_n(s["x0"])}" y="{_n(mid_y - 6)}" width="{_n(max(1, s["x1"] - s["x0"]))}" height="12" rx="3"/>'
            for x, end, keep, d in ((s["x0"], s["start"], held[0], -1), (s["x1"], s["end"], held[1], 1)):
                if end is None:
                    body += _arrow_head((x + d * 8, mid_y), (d, 0))
                elif band.get("ends") in ("open", "half") and not (d == 1 and s.get("joined")):
                    body += f'<circle class="{"head" if keep else "box"}" cx="{_n(x)}" cy="{_n(mid_y)}" r="3.5"/>'
    body += f'<path class="link" d="M{_n(left)} {_n(axis_y)} L{_n(left + plot)} {_n(axis_y)}"/>'
    for x, text in layout["ticks"]:
        body += f'<path class="link" d="M{_n(x)} {_n(axis_y)} L{_n(x)} {_n(axis_y + 5)}"/><text class="edge" x="{_n(x)}" y="{_n(axis_y + 19)}">{esc(text)}</text>'
    if layout["axis_label"]:
        body += f'<text class="edge" x="{_n(left + plot / 2)}" y="{_n(axis_y + 39)}">{esc(layout["axis_label"])}</text>'
    return _svg(layout["width"], layout["height"], body, label, "sd bands")


KEY_NAMES = {"pk": "PK", "fk": "FK", "index": "IDX", "unique": "UQ"}


def schema_html(figure):
    """Each table with its columns, types and keys, and a few rows of what it really holds."""
    out = '<div class="schema">'
    for table in figure["tables"]:
        out += f'<div class="schema-table"><div class="schema-name">{esc(table["name"])}</div><table><thead><tr><th></th><th>Column</th><th>Type</th><th>What it is</th></tr></thead><tbody>'
        for col in table["columns"]:
            key = f'<span class="key k-{esc(col["key"])}">{KEY_NAMES[col["key"]]}</span>' if col.get("key") else ""
            ref = f'<span class="ref">→ {esc(col["ref"])}</span>' if col.get("ref") else ""
            out += f'<tr><td class="k">{key}</td><td class="c">{esc(col["name"])}</td><td class="ty">{esc(col["type"])}</td><td class="w">{esc(col.get("note", ""))}{ref}</td></tr>'
        out += "</tbody></table>"
        if table.get("note"):
            out += f'<p class="schema-note">{esc(table["note"])}</p>'
        if table.get("rows"):
            # A long column name may break after an underscore (a zero-width space), so a narrow column of short values
            # doesn't push the last columns out of the frame.
            # The example rows name their own columns, often fewer than the table has: head them with those, not the table's.
            names = table.get("row_columns") or [c["name"] for c in table["columns"]]
            head = "".join(f"<th>{esc(name).replace('_', '_' + chr(0x200B))}</th>" for name in names)
            if any(len(r) != len(names) for r in table["rows"]):
                raise ValueError(f"{table['name']}: an example row's cells don't match its {len(names)} columns")
            rows = "".join("<tr>" + "".join(f"<td>{esc(v)}</td>" for v in r) + "</tr>" for r in table["rows"])
            out += f'<div class="schema-rows"><div class="schema-rows-title">Example rows</div><table><thead><tr>{head}</tr></thead><tbody>{rows}</tbody></table></div>'
        out += "</div>"
    return out + "</div>"


# A class diagram

MEMBER_CHAR, NAME_CHAR, ROW = 6.7, 7.6, 16
MONO_CHAR = 6.9  # a member line is monospaced (0.6 em at 11.5px): 6.7 left a long line touching the right edge
DIAMOND, TRIANGLE = 16, 11


def member_text(member):
    return member if isinstance(member, str) else member["text"]


def class_size(cls):
    """A box wide enough for its longest line, and tall enough for a header and a compartment for each kind of member."""
    texts = [member_text(m) for m in cls.get("fields", []) + cls.get("methods", [])]
    stereo = f"«{cls['stereotype']}»" if cls.get("stereotype") else ""
    width = max([len(cls["name"]) * NAME_CHAR + 24, len(stereo) * MEMBER_CHAR + 24, 96] + [len(t) * MONO_CHAR + 22 for t in texts])
    head = 40 if stereo else 26
    height = head + sum(len(cls.get(k, [])) * ROW + 10 for k in ("fields", "methods") if cls.get(k))
    return width, max(height, head + 10)


# Which way a relation points on the page: the owner above what it owns; an interface or parent above who implements it.
UPWARD = ("implements", "extends")
PRIORITY = ("implements", "extends", "owns", "holds", "knows", "uses")


PORT_GAP, END_GAP, MIN_END_GAP = 22, 14, 6  # lines on one side of a box; clear space between two ends' markers; less is crowding
SIDE_ROOM = 36  # the least gap two neighbours in a row keep for a line across them


def _marker(kind, at_from):
    """(length along the line, half its width) of what a relation draws at one end."""
    if at_from:
        return (DIAMOND, 5) if kind in ("owns", "holds") else (0, 0)
    if kind in ("implements", "extends"):
        return (TRIANGLE, 6.5)
    if kind in ("uses", "knows", "holds"):
        return (9, 5)
    return (0, 0)


def _pack_ports(items, lo, hi):
    """Places the ends on one side of a box as near as it can to where each wants to be, in order, each far enough from the
    next that their markers don't touch. `items` are (desired, half width of the marker), already in order."""
    m = len(items)
    if hi < lo:
        lo = hi = (lo + hi) / 2
    gaps = [max(PORT_GAP, items[i][1] + items[i + 1][1] + END_GAP) for i in range(m - 1)]
    total = sum(gaps)
    if total > hi - lo:
        gaps = [g * (hi - lo) / total for g in gaps]
    d = [min(max(it[0], lo), hi) for it in items]
    f = list(d)
    for i in range(1, m):
        f[i] = max(d[i], f[i - 1] + gaps[i - 1])
    f[-1] = min(f[-1], hi)
    for i in range(m - 2, -1, -1):
        f[i] = min(f[i], f[i + 1] - gaps[i])
    g = list(d)
    for i in range(m - 2, -1, -1):
        g[i] = min(d[i], g[i + 1] - gaps[i])
    g[0] = max(g[0], lo)
    for i in range(1, m):
        g[i] = max(g[i], g[i - 1] + gaps[i - 1])
    return [(x + y) / 2 for x, y in zip(f, g)], gaps


def classes_layout(classes, relations):
    """Classes in layers, top down, with right-angled connectors in the gaps. Boxes differ in size, so a layer is as tall as
    its tallest box, and its boxes hang from the same top line. A relation that spans layers passes a spacer in each layer
    it crosses, so it goes round the boxes. A relation that would close a loop is drawn against the flow.

    A class may name its `row`. Its layer is then that row, and in this drawing the classes of a row keep the order they
    are listed in; the board engine orders a layer itself (formats/figure.json layout.classes). A relation between two classes of one row runs across: straight between neighbours, under the row when others stand
    between them. Lines on one side of a box take their own ports, spread so their markers keep apart, and a line between
    two boxes that line up runs straight."""
    names = [c["name"] for c in classes]
    index = {name: k for k, name in enumerate(names)}
    n = len(names)
    sizes = [class_size(c) for c in classes]
    rels = [r for r in relations if r["from"] in index and r["to"] in index]
    selfs = [r for r in rels if r["from"] == r["to"]]
    others = [r for r in rels if r["from"] != r["to"]]

    # Layers: a relation joins the downward graph unless it would close a loop; then it is drawn going up.
    down_of = [[] for _ in range(n)]

    def reaches(a, b):
        seen, todo = set(), [a]
        while todo:
            u = todo.pop()
            if u == b:
                return True
            if u not in seen:
                seen.add(u)
                todo += down_of[u]
        return False

    flow = []
    for k in sorted(range(len(others)), key=lambda k: (PRIORITY.index(others[k]["kind"]), k)):
        r = others[k]
        a, b = index[r["from"]], index[r["to"]]
        if r["kind"] in UPWARD:
            a, b = b, a
        if reaches(b, a):
            a, b = b, a
        else:
            down_of[a].append(b)
        flow.append((a, b))

    layer = [0] * n
    changed = True
    while changed:
        changed = False
        for a, b in flow:
            if layer[b] < layer[a] + 1:
                layer[b] = layer[a] + 1
                changed = True
    # A class only pointed down from sits just above the highest thing it points at.
    for u in range(n):
        if not any(b == u for _, b in flow):
            below = [layer[b] for a, b in flow if a == u]
            if below:
                layer[u] = min(below) - 1
    # The author's rows win; a class without one keeps its own layer. Empty layers close up.
    given = {index[c["name"]] for c in classes if c.get("row") is not None}
    for c in classes:
        if c.get("row") is not None:
            layer[index[c["name"]]] = int(c["row"])
    used = sorted(set(layer))
    layer = [used.index(l) for l in layer]

    # Each relation runs down from the upper class to the lower one, or across a row.
    edges, across = [], []  # edges: (upper, lower, relation, reversed: the relation's `from` is the lower end)
    for r in others:
        a, b = index[r["from"]], index[r["to"]]
        if layer[a] == layer[b]:
            across.append((a, b, r))
        elif layer[a] < layer[b]:
            edges.append((a, b, r, False))
        else:
            edges.append((b, a, r, True))

    # Spacers for relations longer than one layer.
    v_layer, dummy, chains = list(layer), [False] * n, []
    for a, b, r, flipped in edges:
        chain = [a]
        for l in range(layer[a] + 1, layer[b]):
            v_layer.append(l)
            dummy.append(True)
            chain.append(len(v_layer) - 1)
        chains.append(chain + [b])
    vertices = len(v_layer)
    up, under, segments = [[] for _ in range(vertices)], [[] for _ in range(vertices)], []
    for chain in chains:
        for u, v in zip(chain, chain[1:]):
            segments.append((u, v))
            up[v].append(u)
            under[u].append(v)
    layers = max(v_layer, default=0) + 1
    rows = [[v for v in range(vertices) if v_layer[v] == l] for l in range(layers)]

    def positions(rs):
        p = [0] * vertices
        for r in rs:
            for i, v in enumerate(r):
                p[v] = i
        return p

    def crossings(rs):
        p, count = positions(rs), 0
        for i, s in enumerate(segments):
            for t in segments[i + 1:]:
                if v_layer[s[0]] == v_layer[t[0]] and (p[s[0]] - p[t[0]]) * (p[s[1]] - p[t[1]]) < 0:
                    count += 1
        return count

    def keep_listed(row):
        """Classes the author placed stay in the order they are listed; spacers move round them."""
        slots = [i for i, v in enumerate(row) if v in given]
        for i, v in zip(slots, sorted(row[i] for i in slots)):
            row[i] = v

    def reorder(rs, l, near):
        p = positions(rs)
        key = lambda v: sum(p[x] for x in near[v]) / len(near[v]) if near[v] else p[v]
        rs[l].sort(key=lambda v: (key(v), p[v]))
        keep_listed(rs[l])

    best, best_count = [list(r) for r in rows], crossings(rows)
    for _ in range(8):
        for sweep in (range(1, layers), range(layers - 2, -1, -1)):
            for l in sweep:
                reorder(rows, l, up if sweep.step > 0 else under)
            c = crossings(rows)
            if c < best_count:
                best, best_count = [list(r) for r in rows], c
    rows = best

    # Across a row: neighbours are joined straight, others under the row.
    pos = {v: i for row in rows for i, v in enumerate(row)}
    side, below = [], []
    room = {}
    for j, (a, b, r) in enumerate(across):
        row = rows[layer[a]]
        lo, hi = sorted((pos[a], pos[b]))
        if any(v < n for v in row[lo + 1:hi]):
            below.append(j)
            continue
        side.append(j)
        pair = (row[lo], row[hi])
        need = _marker(r["kind"], True)[0] + _marker(r["kind"], False)[0] + 12 + (label_width(r["label"]) if r.get("label") else 0)
        room[pair] = max(room.get(pair, 0), SIDE_ROOM, need)

    # A box with many lines on one side grows wide enough to give each its own port.
    halves = {}
    for k, chain in enumerate(chains):
        kind, flipped = edges[k][2]["kind"], edges[k][3]
        halves.setdefault((chain[0], "bottom"), []).append(_marker(kind, not flipped)[1])
        halves.setdefault((chain[-1], "top"), []).append(_marker(kind, flipped)[1])
    for j in below:
        a, b, r = across[j]
        halves.setdefault((a, "bottom"), []).append(_marker(r["kind"], True)[1])
        halves.setdefault((b, "bottom"), []).append(_marker(r["kind"], False)[1])
    for (v, _), hs in halves.items():
        least = (len(hs) - 1) * max(PORT_GAP, 2 * max(hs) + END_GAP) + 28
        if least > sizes[v][0]:
            sizes[v] = (least, sizes[v][1])

    # Across: each box as wide as it is, plus room for a loop to itself on its right.
    loop_room = [0.0] * n
    for r in selfs:
        u = index[r["from"]]
        many = sum(1 for q in selfs if q["from"] == r["from"])
        loop_room[u] = max(loop_room[u], 26 + 14 * (many - 1) + (label_width(r["label"]) + 4 if r.get("label") else 0))
    width = [sizes[v][0] + 2 * loop_room[v] if v < n else 16 for v in range(vertices)]
    sep = lambda a, b: (width[a] + width[b]) / 2 + max(14 if dummy[a] or dummy[b] else 30, room.get((a, b), 0))
    c = [0.0] * vertices

    def pack(row, desired):
        if not row:
            return
        fwd, bwd = list(desired), list(desired)
        for i in range(1, len(row)):
            fwd[i] = max(desired[i], fwd[i - 1] + sep(row[i - 1], row[i]))
        for i in range(len(row) - 2, -1, -1):
            bwd[i] = min(desired[i], bwd[i + 1] - sep(row[i], row[i + 1]))
        for i, v in enumerate(row):
            c[v] = (fwd[i] + bwd[i]) / 2

    for r in rows:
        pack(r, [0.0] * len(r))
    mean = lambda vs, v: sum(c[x] for x in vs) / len(vs) if vs else c[v]
    for _ in range(4):
        for l in range(1, layers):
            pack(rows[l], [mean(up[v], v) for v in rows[l]])
        for l in range(layers - 2, -1, -1):
            pack(rows[l], [mean(under[v], v) for v in rows[l]])
    for l in range(1, layers):
        pack(rows[l], [mean(up[v], v) for v in rows[l]])
    # The drawing is as wide as its widest row packed tight: that row closes up, and no other row reaches past it.
    need = [(width[r[0]] + width[r[-1]]) / 2 + sum(sep(a, b) for a, b in zip(r, r[1:])) if r else 0 for r in rows]
    if rows and any(rows):
        widest = max(range(layers), key=lambda l: need[l])
        middle = (c[rows[widest][0]] - width[rows[widest][0]] / 2 + c[rows[widest][-1]] + width[rows[widest][-1]] / 2) / 2
        lo, hi = middle - need[widest] / 2, middle + need[widest] / 2
        for r in rows:
            for i, v in enumerate(r):
                c[v] = max(c[v], lo + width[v] / 2 if i == 0 else c[r[i - 1]] + sep(r[i - 1], v))
            for i in range(len(r) - 1, -1, -1):
                v = r[i]
                c[v] = min(c[v], hi - width[v] / 2 if i == len(r) - 1 else c[r[i + 1]] - sep(v, r[i + 1]))
    margin = 12
    low = min((c[v] - width[v] / 2 for v in range(vertices)), default=0)
    for v in range(vertices):
        c[v] += margin - low
    high = max((c[v] + width[v] / 2 for v in range(vertices)), default=0)

    # Ports: every line into or out of the top or bottom of a box takes its own place along that side.
    clamp = lambda x, lo, hi: min(max(x, lo), hi)
    span = lambda v: (c[v] - sizes[v][0] / 2 + 14, c[v] + sizes[v][0] / 2 - 14)
    half = lambda kind, at_from: _marker(kind, at_from)[1] or 1.5
    ends = {}  # (box, side) -> [(key, desired, the other end's x, half the marker's width)]
    for k, chain in enumerate(chains):
        a, b = chain[0], chain[-1]
        kind, flipped = edges[k][2]["kind"], edges[k][3]
        if len(chain) == 2:
            lo, hi = max(span(a)[0], span(b)[0]), min(span(a)[1], span(b)[1])
            if lo <= hi:  # they line up: one straight line
                da = db = clamp((c[a] + c[b]) / 2, lo, hi)
            else:
                da, db = clamp(c[b], *span(a)), c[b]
        else:
            da, db = clamp(c[chain[1]], *span(a)), clamp(c[chain[-2]], *span(b))
        # The end with a multiplicity keeps room for it beside the line, so a neighbouring line doesn't crowd it.
        many = _many(edges[k][2])
        room = 8 + (label_width(many) - 4) / 2 if many else 0
        ends.setdefault((a, "bottom"), []).append((("c", k, 0), da, c[chain[1]], max(half(kind, not flipped), room if flipped else 0)))
        ends.setdefault((b, "top"), []).append((("c", k, 1), db, c[chain[-2]], max(half(kind, flipped), 0 if flipped else room)))
    for j in below:
        a, b, r = across[j]
        ends.setdefault((a, "bottom"), []).append((("u", j, 0), clamp(c[b], *span(a)), c[b], half(r["kind"], True)))
        ends.setdefault((b, "bottom"), []).append((("u", j, 1), clamp(c[a], *span(b)), c[a], half(r["kind"], False)))
    port, gap_of = {}, {}
    for (v, _), items in ends.items():
        items.sort(key=lambda it: (it[2], it[1], it[0]))  # in the order of where the lines go, so they don't cross
        xs, gaps = _pack_ports([(it[1], it[3]) for it in items], *span(v))
        for i, (it, x) in enumerate(zip(items, xs)):
            port[it[0]] = x
        gap_of[id(items)] = gaps

    def fits(key, x):
        """Whether the end `key` can move to x and keep its order and its distance from its neighbours."""
        for (v, _), items in ends.items():
            keys = [it[0] for it in items]
            if key not in keys:
                continue
            i, gaps = keys.index(key), gap_of[id(items)]
            lo, hi = span(v)
            if not lo - 0.01 <= x <= hi + 0.01:
                return False
            if i > 0 and x - port[keys[i - 1]] < gaps[i - 1] - 0.01:
                return False
            if i < len(keys) - 1 and port[keys[i + 1]] - x < gaps[i] - 0.01:
                return False
            return True
        return False

    # A line between two boxes that line up runs straight down when one of its ends can move to the other's place.
    for _ in range(2):
        for k, chain in enumerate(chains):
            if len(chain) != 2:
                continue
            out, into = ("c", k, 0), ("c", k, 1)
            if abs(port[out] - port[into]) < 0.5:
                continue
            if fits(into, port[out]):
                port[into] = port[out]
            elif fits(out, port[into]):
                port[out] = port[into]
    port_out = [port[("c", k, 0)] for k in range(len(chains))]
    port_in = [port[("c", k, 1)] for k in range(len(chains))]

    # A spacer close to where its line already runs moves onto it, so the line has no small jog.
    for k, chain in enumerate(chains):
        here = port_out[k]
        for v in chain[1:-1]:
            if abs(c[v] - here) < 9:
                c[v] = here
            here = c[v]
        if len(chain) > 2 and abs(port_in[k] - here) < 9 and fits(("c", k, 1), here):
            port[("c", k, 1)] = port_in[k] = here

    # Two lines must not run down the same x in one gap, where one would hide the other: a port moves aside.
    def uprights():
        """(gap, x, line, upper part, lower part, the port that can move) for each upright piece in a gap."""
        out = []
        for k, chain in enumerate(chains):
            here = port[("c", k, 0)]
            for i, (u, v) in enumerate(zip(chain, chain[1:])):
                last = i == len(chain) - 2
                there = port[("c", k, 1)] if last else c[v]
                g = v_layer[u]
                if abs(there - here) < 0.5:
                    out.append((g, here, k, True, True, ("c", k, 0) if i == 0 else (("c", k, 1) if last else None)))
                else:
                    out.append((g, here, k, True, False, ("c", k, 0) if i == 0 else None))
                    out.append((g, there, k, False, True, ("c", k, 1) if last else None))
                here = there
        for j in below:
            a, b, _ = across[j]
            out += [(layer[a], port[("u", j, 0)], ("u", j), True, False, ("u", j, 0)), (layer[a], port[("u", j, 1)], ("u", j), True, False, ("u", j, 1))]
        return out

    for _ in range(12):
        moved = False
        pieces = uprights()
        for i, p in enumerate(pieces):
            for q in pieces[i + 1:]:
                if p[0] != q[0] or p[2] == q[2] or abs(p[1] - q[1]) >= 3 or not ((p[3] and q[4]) or (p[4] and q[3])):
                    continue
                for key in (q[5], p[5]):
                    if key is None:
                        continue
                    for d in (8, -8, 12, -12, 16, -16, 24, -24, 32, -32):
                        if fits(key, port[key] + d) and all(abs(port[key] + d - r[1]) >= 3 for r in pieces if r[0] == p[0] and r[5] != key):
                            port[key] += d
                            moved = True
                            break
                    else:
                        continue
                    break
            if moved:
                break
        if not moved:
            break
    port_out = [port[("c", k, 0)] for k in range(len(chains))]
    port_in = [port[("c", k, 1)] for k in range(len(chains))]

    # Horizontal runs in one gap take separate tracks. The last gap is under the bottom row, for lines across it.
    runs = [[] for _ in range(layers)]
    for k, chain in enumerate(chains):
        here = port_out[k]
        for i, (u, v) in enumerate(zip(chain, chain[1:])):
            there = port_in[k] if i == len(chain) - 2 else c[v]
            if abs(there - here) >= 0.5:
                runs[v_layer[u]].append((min(here, there), max(here, there), (k, i)))
            here = there
    for j in below:
        a, b, _ = across[j]
        xa, xb = port[("u", j, 0)], port[("u", j, 1)]
        runs[layer[a]].append((min(xa, xb), max(xa, xb), ("u", j)))
    tracks, track_counts = {}, []
    for group in runs:
        taken = []
        for lo, hi, key in sorted(group):
            for t, end in enumerate(taken):
                if end + 14 < lo:
                    taken[t] = hi
                    tracks[key] = t
                    break
            else:
                taken.append(hi)
                tracks[key] = len(taken) - 1
        track_counts.append(max(len(taken), 1))

    band = [max([sizes[v][1] for v in rows[l] if v < n] + [0]) for l in range(layers)]
    labelled = []
    for g in range(layers):
        rs = [edges[k][2] for k, ch in enumerate(chains) if v_layer[ch[0]] <= g < v_layer[ch[-1]]]
        rs += [across[j][2] for j in below if layer[across[j][0]] == g]
        labelled.append(any(r.get("label") or r.get("many") for r in rs))
    gaps = [26 + 12 * (track_counts[g] - 1) + 26 + (22 if labelled[g] else 0) for g in range(layers - 1)]
    bottom = [j for j in below if layer[across[j][0]] == layers - 1]
    gaps.append(26 + 12 * (track_counts[-1] - 1) + 4 + (22 if labelled[-1] else 0) if bottom else 0)
    tops = [margin + 6]
    for l in range(1, layers):
        tops.append(tops[-1] + band[l - 1] + gaps[l - 1])
    total_h = tops[-1] + band[-1] + gaps[-1] + margin
    for r in selfs:
        u = index[r["from"]]
        total_h = max(total_h, tops[v_layer[u]] + sizes[u][1] + margin)

    def track_at(key, g):
        return tops[g] + band[g] + 26 + (11 if labelled[g] else 0) + tracks[key] * 12

    boxes = {}
    for i in range(n):
        w, h = sizes[i]
        boxes[names[i]] = (c[i] - w / 2, tops[v_layer[i]], w, h)

    routes = []
    route = lambda r, pts: {"from": r["from"], "to": r["to"], "kind": r["kind"], "label": r.get("label"), "many": _many(r), "points": pts, "label_at": None}
    for k, chain in enumerate(chains):
        a, b, r, flipped = edges[k]
        start = chain[0]
        pts = [(port_out[k], tops[v_layer[start]] + sizes[start][1])]
        here = port_out[k]
        for i, (u, v) in enumerate(zip(chain, chain[1:])):
            there = port_in[k] if i == len(chain) - 2 else c[v]
            if (k, i) in tracks and abs(there - here) >= 0.5:
                t = track_at((k, i), v_layer[u])
                pts += [(here, t), (there, t)]
            if i < len(chain) - 2:
                # Through the spacer's layer, then on below it.
                pts.append((there, tops[v_layer[v]] + band[v_layer[v]]))
            else:
                pts.append((there, tops[v_layer[v]]))
            here = there
        pts = _straighten(pts)
        routes.append(route(r, list(reversed(pts)) if flipped else pts))
    for j in below:
        a, b, r = across[j]
        xa, xb, t = port[("u", j, 0)], port[("u", j, 1)], track_at(("u", j), layer[a])
        routes.append(route(r, [(xa, boxes[names[a]][1] + sizes[a][1]), (xa, t), (xb, t), (xb, boxes[names[b]][1] + sizes[b][1])]))
    # Neighbours: level lines between the facing sides, spread down the shorter box.
    pairs = {}
    for j in side:
        a, b, _ = across[j]
        pairs.setdefault(tuple(sorted((a, b), key=lambda v: pos[v])), []).append(j)
    for (left, right), js in pairs.items():
        top, h = tops[layer[left]], min(sizes[left][1], sizes[right][1])
        # Below both names, so a line never leaves a box where its name band meets its members.
        head = max(40 if classes[v].get("stereotype") else 26 for v in (left, right))
        for i, j in enumerate(js):
            a, b, r = across[j]
            y = clamp(top + h / 2 + (i - (len(js) - 1) / 2) * 20, top + 14, top + h - 8)
            if top + head + 10 <= top + h - 8:
                y = clamp(y, top + head + 10, top + h - 8)
            ends_x = {left: c[left] + sizes[left][0] / 2, right: c[right] - sizes[right][0] / 2}
            routes.append(route(r, [(ends_x[a], y), (ends_x[b], y)]))
    # Loops to itself on a box's right: one under another while they fit, else one around another, labels outside.
    loops = {}
    for r in selfs:
        loops.setdefault(r["from"], []).append(r)
    for name, rs in loops.items():
        x, y, w, h = boxes[name]
        y0 = max(y + min(h - 14, (40 if any(c_["name"] == name and c_.get("stereotype") for c_ in classes) else 26) + 8), y + 8)
        stacked = y0 + 40 * (len(rs) - 1) + 22 <= y + h - 4
        outer = 22 + (0 if stacked else 14 * (len(rs) - 1))
        for k, r in enumerate(rs):
            if stacked:
                y1, out = y0 + 40 * k, 22
                y2 = y1 + 22
                label_y = (y1 + y2) / 2
            else:
                mid = y + h / 2
                y1, y2, out = max(y + 4, mid - 11 - 20 * k), min(y + h - 4, mid + 11 + 20 * k), 22 + 14 * k
                label_y = mid + (k - (len(rs) - 1) / 2) * 19
            loop = route(r, [(x + w, y1), (x + w + out, y1), (x + w + out, y2), (x + w, y2)])
            if r.get("label"):
                loop["label_at"] = (x + w + (out if stacked else outer) + 4 + label_width(r["label"]) / 2, label_y)
            routes.append(loop)

    _place_ends(routes, boxes)
    right = max(high + margin, max((x + w for x, _, w, _ in boxes.values()), default=0) + margin)
    _place_class_labels(routes, boxes, [m["rect"] for r in routes for m in r.get("ends", [])] + _marker_rects(routes), right)
    size = (right, total_h)
    for r in routes:
        if r.get("label_at"):
            size = (max(size[0], r["label_at"][0] + label_width(r["label"]) / 2 + 4), size[1])
        for e in r.get("ends", []):
            size = (max(size[0], e["rect"][0] + e["rect"][2] + 4), size[1])
    return {"boxes": boxes, "routes": routes, "size": size}


def _many(r):
    many = r.get("many")
    return None if not many else ("*" if many is True else str(many))


def _straighten(pts):
    """Drops points that repeat or sit on a straight run, so a line has only the corners it needs."""
    out = []
    for p in pts:
        if out and abs(out[-1][0] - p[0]) < 0.5 and abs(out[-1][1] - p[1]) < 0.5:
            continue
        if len(out) >= 2:
            a, b = out[-2], out[-1]
            if (abs(a[0] - b[0]) < 0.5 and abs(b[0] - p[0]) < 0.5) or (abs(a[1] - b[1]) < 0.5 and abs(b[1] - p[1]) < 0.5):
                out[-1] = p
                continue
        out.append(p)
    return out


def _marker_rects(routes):
    """The space each diamond, triangle and arrowhead takes, so nothing is written on it."""
    rects = []
    for r in routes:
        pts = r["points"]
        for tip, before, at_from in ((pts[0], pts[1], True), (pts[-1], pts[-2], False)):
            length, half = _marker(r["kind"], at_from)
            if not length:
                continue
            d = _direction(before, tip)
            back = (tip[0] - d[0] * length, tip[1] - d[1] * length)
            ax, ay = abs(d[1]) * half, abs(d[0]) * half
            x0, x1, y0, y1 = min(tip[0], back[0]) - ax, max(tip[0], back[0]) + ax, min(tip[1], back[1]) - ay, max(tip[1], back[1]) + ay
            rects.append((x0, y0, x1 - x0, y1 - y0))
    return rects


def _inflate(rect, by):
    return (rect[0] - by, rect[1] - by, rect[2] + 2 * by, rect[3] + 2 * by)


def _place_ends(routes, boxes):
    """A multiplicity sits beside the line just outside the box it counts, on whichever side is clear of every line."""
    placed = [_inflate(b, 2) for b in boxes.values()] + _marker_rects(routes)
    segments = [s for r in routes for s in zip(r["points"], r["points"][1:])]
    for r in routes:
        r["ends"] = []
        if not r.get("many"):
            continue
        tip, before = r["points"][-1], r["points"][-2]
        d = _direction(before, tip)
        w = label_width(r["many"]) - 4
        if abs(d[1]) > 0.5:  # upright: beside it, just outside the box
            options = [(tip[0] + s * (8 + w / 2), tip[1] - d[1] * along) for along in (14, 30) for s in (1, -1)]
        else:  # level: above or below it, clear of the arrowhead
            x = tip[0] - d[0] * (w / 2 + 12)
            options = [(x, tip[1] + s * 12) for s in (-1, 1)]
        chosen = None
        for strict in (True, False):
            for x, y in options:
                rect = (x - w / 2, y - 7, w, 14)
                if any(_hit(rect, p) for p in placed):
                    continue
                if strict and any(_segment_hits(s, _inflate(rect, 1)) for s in segments):
                    continue
                chosen = (x, y)
                break
            if chosen:
                break
        chosen = chosen or options[0]
        rect = (chosen[0] - w / 2, chosen[1] - 7, w, 14)
        placed.append(rect)
        r["ends"].append({"text": r["many"], "at": chosen, "rect": rect})


def _place_class_labels(routes, boxes, obstacles, right):
    """A class diagram's label sits beside its line, never on a line: by an upright stretch first, then above or below a
    level one, and only when nothing else is clear, on the line itself, which the check then fails. A place inside the
    boxes' width comes first, so a label doesn't make the drawing wider."""
    placed = [_inflate(b, 3) for b in boxes.values()] + list(obstacles)
    placed += [(r["label_at"][0] - label_width(r["label"]) / 2, r["label_at"][1] - 8.5, label_width(r["label"]), 17) for r in routes if r.get("label") and r.get("label_at")]
    segments = [s for r in routes for s in zip(r.get("points") or [], (r.get("points") or [])[1:])]
    for route in routes:
        if not route["label"] or route.get("label_at") or not route.get("points"):
            continue
        w, h = label_width(route["label"]), 17
        stretches = sorted(zip(route["points"], route["points"][1:]), key=lambda s: -(abs(s[0][0] - s[1][0]) + abs(s[0][1] - s[1][1])))
        candidates = []
        for s in stretches:
            if abs(s[0][0] - s[1][0]) < 0.5 and abs(s[0][1] - s[1][1]) >= h + 6:
                for t in (0.5, 0.3, 0.7, 0.15, 0.85):
                    y = s[0][1] + (s[1][1] - s[0][1]) * t
                    candidates += [(s[0][0] + w / 2 + 6, y), (s[0][0] - w / 2 - 6, y)]
        for s in stretches:
            if abs(s[0][1] - s[1][1]) < 0.5:
                for t in (0.5, 0.3, 0.7, 0.15, 0.85):
                    x = s[0][0] + (s[1][0] - s[0][0]) * t
                    candidates += [(x, s[0][1] - h / 2 - 4), (x, s[0][1] + h / 2 + 4)]
        on_line = [(s[0][0] + (s[1][0] - s[0][0]) / 2, s[0][1] + (s[1][1] - s[0][1]) / 2) for s in stretches]
        own = list(zip(route["points"], route["points"][1:]))
        chosen = None
        # Clear of everything inside the width, then anywhere; failing that, at least off its own line; then on it.
        for inside, lines in ((True, segments), (False, segments), (False, own), (False, [])):
            for x, y in candidates + (on_line if not lines else []):
                rect = (x - w / 2, y - h / 2, w, h)
                if inside and not (0 <= rect[0] and rect[0] + rect[2] <= right - 4):
                    continue
                if any(_hit(rect, r) for r in placed) or any(_segment_hits(s, _inflate(rect, 1)) for s in lines):
                    continue
                chosen = (x, y)
                break
            if chosen:
                break
        route["label_at"] = chosen or on_line[0]
        placed.append((route["label_at"][0] - w / 2, route["label_at"][1] - h / 2, w, h))


def _end_side(point, box):
    x, y, w, h = box
    for side, along, at in (("top", 0, abs(point[1] - y)), ("bottom", 0, abs(point[1] - y - h)), ("left", 1, abs(point[0] - x)), ("right", 1, abs(point[0] - x - w))):
        if at < 0.5:
            return side, point[along]
    return None, None


def classes_problems(layout):
    """The drawing rules of every figure; a label or a multiplicity on a box, on another label, on an end's marker or on
    any line; two lines drawn as one; and two ends on one side of a box so close their markers crowd."""
    problems = layout_problems(layout)
    routes = layout["routes"]
    ends = [(e["text"], e["rect"]) for r in routes for e in r.get("ends", [])]
    labels = [(r["label"], (r["label_at"][0] - label_width(r["label"]) / 2, r["label_at"][1] - 8.5, label_width(r["label"]), 17)) for r in routes if r.get("label_at")]
    for i, (t, rect) in enumerate(ends):
        for name, box in layout["boxes"].items():
            if _hit(rect, box):
                problems.append(f"multiplicity '{t}' covers {name}")
        for u, other in labels + ends[i + 1:]:
            if _hit(rect, other):
                problems.append(f"multiplicity '{t}' covers '{u}'")
    markers = _marker_rects(routes)
    for t, rect in labels + ends:
        if any(_hit(rect, m) for m in markers):
            problems.append(f"'{t}' covers the end of a line")
    # A label or a multiplicity crossed by a line reads as that line's, or as a line cut in two.
    for j, r in enumerate(routes):
        marks = [(f"label '{r['label']}'", (r["label_at"][0] - label_width(r["label"]) / 2, r["label_at"][1] - 8.5, label_width(r["label"]), 17))] if r.get("label_at") else []
        marks += [(f"multiplicity '{e['text']}'", e["rect"]) for e in r.get("ends", [])]
        for what, rect in marks:
            for i, other in enumerate(routes):
                if any(_segment_hits(s, rect) for s in zip(other["points"], other["points"][1:])):
                    if i == j:
                        problems.append(f"{what} of {r['from']} {r['kind']} {r['to']} sits on its own line")
                    else:
                        problems.append(f"{what} of {r['from']} {r['kind']} {r['to']} is crossed by the line {other['from']} {other['kind']} {other['to']}")
                    break
    # Two lines drawn on top of each other read as one.
    for j, r in enumerate(routes):
        for other in routes[j + 1:]:
            if any(_overlap(a, b) for a in zip(r["points"], r["points"][1:]) for b in zip(other["points"], other["points"][1:])):
                problems.append(f"the lines {r['from']} {r['kind']} {r['to']} and {other['from']} {other['kind']} {other['to']} run on top of each other")
    # Ends on one side of a box keep their markers apart.
    sides = {}
    for r in routes:
        for point, name, at_from in ((r["points"][0], r["from"], True), (r["points"][-1], r["to"], False)):
            side, at = _end_side(point, layout["boxes"][name])
            if side:
                sides.setdefault((name, side), []).append((at, _marker(r["kind"], at_from)[1] or 1.5, f"{r['from']} {r['kind']} {r['to']}"))
    for (name, side), items in sides.items():
        items.sort()
        for (a, ha, ra), (b, hb, rb) in zip(items, items[1:]):
            if b - a - ha - hb < MIN_END_GAP:
                problems.append(f"the ends of {ra} and {rb} crowd on the {side} of {name}")
    return problems


def _overlap(a, b):
    """Whether two level or upright segments lie along the same line for more than a few points."""
    for axis in (0, 1):
        other = 1 - axis
        if all(abs(s[0][axis] - s[1][axis]) < 0.5 for s in (a, b)) and abs(a[0][axis] - b[0][axis]) < 2:
            lo = max(min(a[0][other], a[1][other]), min(b[0][other], b[1][other]))
            hi = min(max(a[0][other], a[1][other]), max(b[0][other], b[1][other]))
            if hi - lo > 4:
                return True
    return False


def _diamond(tip, d, cls):
    """A diamond whose point touches the box, along the line's direction `d` (pointing into the box)."""
    back = (tip[0] - d[0] * DIAMOND, tip[1] - d[1] * DIAMOND)
    mid = (tip[0] - d[0] * DIAMOND / 2, tip[1] - d[1] * DIAMOND / 2)
    side = (-d[1] * 5, d[0] * 5)
    return f'<polygon class="{cls}" points="{_n(tip[0])},{_n(tip[1])} {_n(mid[0] + side[0])},{_n(mid[1] + side[1])} {_n(back[0])},{_n(back[1])} {_n(mid[0] - side[0])},{_n(mid[1] - side[1])}"/>'


def _triangle(tip, d):
    base = (tip[0] - d[0] * TRIANGLE, tip[1] - d[1] * TRIANGLE)
    side = (-d[1] * 6.5, d[0] * 6.5)
    return f'<polygon class="rel-hollow" points="{_n(tip[0])},{_n(tip[1])} {_n(base[0] + side[0])},{_n(base[1] + side[1])} {_n(base[0] - side[0])},{_n(base[1] - side[1])}"/>'


def _open_arrow(tip, d):
    back = (tip[0] - d[0] * 9, tip[1] - d[1] * 9)
    side = (-d[1] * 5, d[0] * 5)
    return f'<polyline class="rel-open" points="{_n(back[0] + side[0])},{_n(back[1] + side[1])} {_n(tip[0])},{_n(tip[1])} {_n(back[0] - side[0])},{_n(back[1] - side[1])}"/>'


def _direction(a, b):
    """The unit step from a to b."""
    length = max(abs(b[0] - a[0]) + abs(b[1] - a[1]), 1e-9)
    return ((b[0] - a[0]) / length, (b[1] - a[1]) / length)


def classes_svg(layout, classes, label):
    """UML as people learnt it: a box per class with its name, then its fields, then its methods; a filled diamond on the
    owner for composition, a hollow one for aggregation, a hollow triangle on the parent, dashes for implements and uses."""
    lines = ""
    for r in layout["routes"]:
        pts, kind = r["points"], r["kind"]
        start_d = _direction(pts[1], pts[0])  # towards the `from` box
        end_d = _direction(pts[-2], pts[-1])  # towards the `to` box
        head, tail = "", ""
        cut_start, cut_end = 0, 0
        if kind == "owns":
            head, cut_start = _diamond(pts[0], start_d, "rel-filled"), DIAMOND
        elif kind == "holds":
            head, cut_start = _diamond(pts[0], start_d, "rel-hollow"), DIAMOND
        if kind in ("implements", "extends"):
            tail, cut_end = _triangle(pts[-1], end_d), TRIANGLE
        elif kind in ("uses", "knows", "holds"):
            tail = _open_arrow(pts[-1], end_d)
        line = list(pts)
        line[0] = (pts[0][0] - start_d[0] * cut_start, pts[0][1] - start_d[1] * cut_start)
        line[-1] = (pts[-1][0] - end_d[0] * cut_end, pts[-1][1] - end_d[1] * cut_end)
        dash = " dash" if kind in ("implements", "uses") else ""
        lines += f'<path class="rel{dash}" d="{_rounded(line, 6)}"/>' + head + tail
    by_name = {c["name"]: c for c in classes}
    shapes = ""
    for name, (x, y, w, h) in layout["boxes"].items():
        cls = by_name[name]
        added = " cls-added" if cls.get("stage") else ""
        stereo = cls.get("stereotype")
        head_h = 40 if stereo else 26
        shapes += f'<g><rect class="box{added}" x="{_n(x)}" y="{_n(y)}" width="{_n(w)}" height="{_n(h)}" rx="3"/>'
        shapes += f'<rect class="cls-head" x="{_n(x)}" y="{_n(y)}" width="{_n(w)}" height="{head_h}" rx="3"/>'
        if stereo:
            shapes += f'<text class="cls-stereo" x="{_n(x + w / 2)}" y="{_n(y + 15)}">«{esc(stereo)}»</text>'
        shapes += f'<text class="name" x="{_n(x + w / 2)}" y="{_n(y + head_h - 9)}">{esc(name)}</text>'
        at = y + head_h
        for key in ("fields", "methods"):
            members = cls.get(key, [])
            if not members:
                continue
            shapes += f'<line class="cls-rule" x1="{_n(x)}" y1="{_n(at)}" x2="{_n(x + w)}" y2="{_n(at)}"/>'
            at += 5
            for m in members:
                accent = " t-accent" if isinstance(m, dict) and m.get("stage") else ""
                shapes += f'<text class="cls-member{accent}" x="{_n(x + 10)}" y="{_n(at + 12)}" text-anchor="start">{esc(member_text(m))}</text>'
                at += ROW
            at += 5
        shapes += "</g>"
    labels = ""
    for r in layout["routes"]:
        if r.get("label_at"):
            lx, ly = r["label_at"]
            w = label_width(r["label"])
            labels += f'<rect class="tag" x="{_n(lx - w / 2)}" y="{_n(ly - 8.5)}" width="{_n(w)}" height="17" rx="4"/><text class="edge" x="{_n(lx)}" y="{_n(ly + 3.8)}">{esc(r["label"])}</text>'
        for e in r.get("ends", []):
            labels += f'<text class="edge" x="{_n(e["at"][0])}" y="{_n(e["at"][1] + 3.8)}">{esc(e["text"])}</text>'
    return _svg(layout["size"][0], layout["size"][1], lines + shapes + labels, label, "sd uml")


# A state diagram


def states_layout(states, transitions):
    """States across the page in the order things happen, from a start dot. A transition back runs under the states; a
    transition to the same state is a loop on top of it, its labels close above the loop."""
    nodes = [{"id": s["id"], "label": s["label"], "kind": "state"} for s in states]
    longest = max((len(s["label"]) for s in states), default=6)
    box = (max(110, min(longest, 22) * 6.8 + 28), 44)
    moves = [t for t in transitions if t["from"] != t["to"]]
    loops = [t for t in transitions if t["from"] == t["to"]]
    layout = graph_layout(nodes, moves, across=True, box=box, gap=56)
    for r in layout["routes"]:
        r["label_at"] = None
    boxes, routes = layout["boxes"], layout["routes"]
    width, height = layout["size"]

    # Loops: one on top of each state that has any, with a line of label for each transition it stands for, as a
    # diagram drawn by hand lists them. The labels sit close on the loop as one block, so a row of looped states never
    # reads as loose text over the boxes. The space under the states is the rail's, for transitions back.
    up_room, loop_routes, by_state = 0, [], {}
    for t in loops:
        by_state.setdefault(t["from"], []).append(t)
    for state, ts in by_state.items():
        x, y, w, h = boxes[state]
        reach, half, cx = 22, min(w / 2 - 14, 24), x + w / 2
        tip = y - reach
        pts = [(cx - half, y), (cx - half, tip), (cx + half, tip), (cx + half, y)]
        for i, t in enumerate(ts):
            loop_routes.append({"from": state, "to": state, "label": t["label"], "async": False, "tone": None, "points": pts if i == 0 else None,
                                "label_at": (cx, tip - 10 - i * 17), "back": False, "loop": True})
            width = max(width, cx + label_width(t["label"]) / 2 + 8)
        up_room = max(up_room, reach + 18.5 + (len(ts) - 1) * 17 + 8)

    def shift(p, dx, dy):
        return (p[0] + dx, p[1] + dy)

    start = next((s["id"] for s in states if s.get("start")), states[0]["id"] if states else None)
    dot_room = 40
    dx, dy = dot_room, up_room
    boxes = {k: (b[0] + dx, b[1] + dy, b[2], b[3]) for k, b in boxes.items()}
    for r in routes + loop_routes:
        r["points"] = [shift(p, dx, dy) for p in r["points"]] if r["points"] else None
        if r.get("label_at"):
            r["label_at"] = shift(r["label_at"], dx, dy)
    all_routes = routes + loop_routes
    # Labels left of a loop's line can push past the left edge; keep everything on the page.
    left = min([b[0] for b in boxes.values()] + [r["label_at"][0] - label_width(r["label"]) / 2 for r in loop_routes]) - 12
    if left < dot_room:
        more = dot_room - left
        boxes = {k: (b[0] + more, b[1], b[2], b[3]) for k, b in boxes.items()}
        for r in all_routes:
            r["points"] = [shift(p, more, 0) for p in r["points"]] if r["points"] else None
            if r.get("label_at"):
                r["label_at"] = shift(r["label_at"], more, 0)
    place_labels(all_routes, boxes)
    dot = None
    if start in boxes:
        x, y, w, h = boxes[start]
        dot = (x - 30, y + h / 2)
    xs = [b[0] + b[2] for b in boxes.values()] + [p[0] for r in all_routes for p in r["points"] or []]
    xs += [r["label_at"][0] + label_width(r["label"]) / 2 for r in all_routes if r.get("label_at")]
    ys = [b[1] + b[3] for b in boxes.values()] + [p[1] for r in all_routes for p in r["points"] or []]
    ys += [r["label_at"][1] + 9 for r in all_routes if r.get("label_at")]
    size = (max(xs) + 12, max(ys) + 12)
    shown = dict(boxes)
    if dot:
        shown["start"] = (dot[0] - 7, dot[1] - 7, 14, 14)
    return {"boxes": shown, "routes": all_routes, "size": size, "dot": dot, "start": start}


def states_svg(layout, states, label):
    by_id = {s["id"]: {"id": s["id"], "label": s["label"], "kind": "state"} for s in states}
    lines, labels, shapes = "", "", ""
    if layout.get("dot"):
        x, y = layout["dot"]
        sx = layout["boxes"][layout["start"]][0]
        lines += f'<circle class="dot" cx="{_n(x)}" cy="{_n(y)}" r="6"/>'
        lines += f'<path class="link" d="M{_n(x + 6)} {_n(y)} L{_n(sx - 6)} {_n(y)}"/>' + _arrow_head((sx, y), (1, 0))
    for route in layout["routes"]:
        pts = route["points"]
        if route.get("label_at"):
            x, y = route["label_at"]
            w = label_width(route["label"])
            labels += f'<rect class="tag" x="{_n(x - w / 2)}" y="{_n(y - 8.5)}" width="{_n(w)}" height="17" rx="4"/><text class="edge" x="{_n(x)}" y="{_n(y + 3.8)}">{esc(route["label"])}</text>'
        if not pts:
            continue
        end, before = pts[-1], pts[-2]
        d = _direction(before, end)
        lines += f'<path class="link" d="{_rounded(pts[:-1] + [(end[0] - d[0] * 6, end[1] - d[1] * 6)])}"/>'
        lines += _arrow_head(end, d)
    for node_id, (x, y, w, h) in layout["boxes"].items():
        if node_id in by_id:
            shapes += component(by_id[node_id], x, y, w, h)
    return _svg(layout["size"][0], layout["size"][1], lines + shapes + labels, label, "sd states")


# A time plan


def _timeplan_lines(title, w, most=3, pad=14, char=6.4):
    """A stage's title as it fits a bar `w` wide: on one line, else split between words over two or three lines, as
    evenly as it goes; else as many words as fit and an ellipsis, so a cut title shows it was cut. A bare first word
    could read as a different stage ("When" for "When to retry"). A title keeps `pad` clear of the bar's ends, and
    gives up some of it before it would leave the bar empty. Nothing when not even that fits."""
    lines = _timeplan_fit(title, w, most, pad, char)
    return lines if lines or pad <= 8 else _timeplan_fit(title, w, most, 8, char)


def _timeplan_fit(title, w, most, pad, char=6.4):
    def fits(t):
        return len(t) * char + pad <= w
    words = title.split()

    def splits(ws, n):
        if n == 1:
            yield [" ".join(ws)]
            return
        for k in range(1, len(ws) - n + 2):
            for rest in splits(ws[k:], n - 1):
                yield [" ".join(ws[:k])] + rest
    for n in range(1, min(most, len(words)) + 1):
        ways = [ls for ls in splits(words, n) if all(fits(t) for t in ls)]
        if ways:
            return min(ways, key=lambda ls: max(len(t) for t in ls))
    for k in range(len(words) - 1, 0, -1):
        if fits(" ".join(words[:k]) + "\u2026"):
            return [" ".join(words[:k]) + "\u2026"]
    return []


def timeplan_svg(stages, length, label, rest="Test and tidy", rest_short="Test"):
    """The machine coding round as one bar to scale: each stage's minutes, then what is left for testing and tidying.
    A title too long for its bar wraps; the bar grows to three lines when a title needs them."""
    width, left, right, top = 520, 10, 10, 10  # narrow, so a narrow panel shrinks its text less
    parts = [(s["title"], s["minutes"]) for s in stages if s.get("minutes")]
    spare = length - sum(m for _, m in parts)
    if spare > 0:
        parts.append((rest, spare))
    scale = (width - left - right) / max(length, sum(m for _, m in parts), 1)
    texts, smalls = [], []
    for i, (title, minutes) in enumerate(parts):
        if spare > 0 and i == len(parts) - 1:
            # The time left is the pipeline's own, with a short name for when the long one needs more than two lines.
            lines = _timeplan_lines(title, minutes * scale, most=2)
            if not lines or lines[-1].endswith("\u2026"):
                lines = _timeplan_lines(rest_short, minutes * scale)
        else:
            lines = _timeplan_lines(title, minutes * scale)
        # A stage too short for its title in the usual size gets it smaller, rather than an empty bar.
        small = not lines and bool(_timeplan_lines(title, minutes * scale, char=5.4))
        texts.append(_timeplan_lines(title, minutes * scale, char=5.4) if small else lines)
        smalls.append(small)
    bar_h = 34 if max((len(t) for t in texts), default=1) <= 2 else 46
    body, x, at, ticks = "", left, 0, [(left, "0")]
    for i, (title, minutes) in enumerate(parts):
        w = minutes * scale
        tone = "tp-rest" if spare > 0 and i == len(parts) - 1 else f"tp-{i % 4 + 1}"
        body += f'<rect class="tp-bar {tone}" x="{_n(x + 1)}" y="{top}" width="{_n(max(w - 2, 1))}" height="{bar_h}" rx="3"/>'
        lines = texts[i]
        mid = top + bar_h / 2 + 4  # the baseline that centres one line of 11.5px text
        size = ' style="font-size:9.5px"' if smalls[i] else ""
        if len(lines) == 1:
            body += f'<text class="tp-text" x="{_n(x + w / 2)}" y="{_n(mid)}"{size}>{esc(lines[0])}</text>'
        elif lines:
            spans = "".join(f'<tspan x="{_n(x + w / 2)}" y="{_n(mid + 13 * (k - (len(lines) - 1) / 2))}">{esc(t)}</tspan>'
                            for k, t in enumerate(lines))
            body += f'<text class="tp-text"{size}>{spans}</text>'
        x += w
        at += minutes
        ticks.append((x, f"{at} min" if i == len(parts) - 1 else str(at)))
    # Ticks are centred on their minute; the first and last move in so they stay on the page, and one too close to its
    # neighbour is left out.
    shown, last = "", None
    final = ticks[-1]
    for i, (tx, t) in enumerate(ticks):
        tw = len(t) * 6.2
        if i == len(ticks) - 1:
            x_at = min(tx, width - 2 - tw / 2)
        else:
            x_at = max(tx, 2 + tw / 2)
            if (last is not None and x_at - tw / 2 < last + 6) or final[0] - len(final[1]) * 6.2 - 6 < x_at + tw / 2:
                continue
        shown += f'<text class="tp-tick" x="{_n(x_at)}" y="{top + bar_h + 18}">{esc(t)}</text>'
        last = x_at + tw / 2
    wide = _svg(width, top + bar_h + 28, body + shown, label, "sd timeplan tp-wide")
    return wide + _timeplan_rows(parts, length, spare, label)


def _timeplan_rows(parts, length, spare, label):
    """The same plan for a narrow panel, where one bar would squeeze its titles: a row for each stage, its title and
    minutes on the left and its stretch of the round on a shared scale to the right. The stylesheet shows one of the
    two, by the panel's width."""
    width, track_x, track_w, top = 372, 196, 156, 4
    total = max(length, sum(m for _, m in parts), 1)
    scale = track_w / total
    rows, y, at = "", top, 0
    for i, (title, minutes) in enumerate(parts):
        rest = spare > 0 and i == len(parts) - 1
        lines = _wrap(title, 22)[:2] or [title]
        h = 28 + 14 * (len(lines) - 1)
        mid = y + h / 2
        tone = "tp-rest" if rest else f"tp-{i % 4 + 1}"
        quiet = " tp-quiet" if rest else ""
        first = mid + 4 - 7 * (len(lines) - 1)
        rows += "".join(f'<text class="tp-label{quiet}" x="0" y="{_n(first + 14 * k)}">{esc(t)}</text>' for k, t in enumerate(lines))
        rows += f'<text class="tp-min" x="{track_x - 10}" y="{_n(mid + 4)}">{minutes} min</text>'
        rows += f'<rect class="tp-bar {tone}" x="{_n(track_x + at * scale)}" y="{_n(mid - 8)}" width="{_n(max(minutes * scale, 3))}" height="16" rx="3"/>'
        y += h
        at += minutes
    step = 30 if total >= 90 else 15
    marks = list(range(0, total + 1, step))
    if marks[-1] != total:
        marks.append(total)
    grid, ticks = "", ""
    for m in marks:
        tx = track_x + m * scale
        grid += f'<line class="tp-grid" x1="{_n(tx)}" y1="{top}" x2="{_n(tx)}" y2="{_n(y)}"/>'
        t = f"{m} min" if m == total else str(m)
        tw = len(t) * 6.2
        ticks += f'<text class="tp-tick" x="{_n(min(tx, width - 2 - tw / 2))}" y="{_n(y + 16)}">{esc(t)}</text>'
    svg = f'<svg class="sd timeplan tp-tall" viewBox="0 0 {width} {_n(y + 22)}" style="max-width:{width}px" role="img" aria-label="{esc(label)}">'
    return svg + grid + rows + ticks + "</svg>"
