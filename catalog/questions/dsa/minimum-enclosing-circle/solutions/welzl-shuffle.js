function minEnclosingCircle(xs, ys) {
    const p = xs.map((x, i) => [x, ys[i]]);
    for (let i = p.length - 1; i > 0; i--) {
        const j = Math.floor(Math.random() * (i + 1));
        [p[i], p[j]] = [p[j], p[i]];
    }
    const eps = 1e-7;
    let cx = p[0][0], cy = p[0][1], r = 0;
    for (let i = 1; i < p.length; i++) {
        const [px, py] = p[i];
        let dist = Math.hypot(px - cx, py - cy);
        if (dist <= r + eps) continue;
        cx = px; cy = py; r = 0;
        for (let j = 0; j < i; j++) {
            const [qx, qy] = p[j];
            dist = Math.hypot(qx - cx, qy - cy);
            if (dist <= r + eps) continue;
            cx = (px + qx) / 2; cy = (py + qy) / 2;
            r = Math.hypot(px - qx, py - qy) / 2;
            for (let k = 0; k < j; k++) {
                const [sx, sy] = p[k];
                dist = Math.hypot(sx - cx, sy - cy);
                if (dist <= r + eps) continue;
                const d = 2 * (px * (qy - sy) + qx * (sy - py) + sx * (py - qy));
                if (Math.abs(d) < 1e-12) continue;
                const a2 = px * px + py * py, b2 = qx * qx + qy * qy, c2 = sx * sx + sy * sy;
                cx = (a2 * (qy - sy) + b2 * (sy - py) + c2 * (py - qy)) / d;
                cy = (a2 * (sx - qx) + b2 * (px - sx) + c2 * (qx - px)) / d;
                r = Math.hypot(px - cx, py - cy);
            }
        }
    }
    return [cx, cy, r];
}
