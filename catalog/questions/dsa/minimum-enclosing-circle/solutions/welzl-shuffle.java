class Solution {
    public double[] minEnclosingCircle(int[] xs, int[] ys) {
        int n = xs.length;
        List<double[]> p = new ArrayList<>();
        for (int i = 0; i < n; i++) p.add(new double[]{xs[i], ys[i]});
        Collections.shuffle(p, new Random(7));
        double eps = 1e-7;
        double cx = p.get(0)[0], cy = p.get(0)[1], r = 0;
        for (int i = 1; i < n; i++) {
            double px = p.get(i)[0], py = p.get(i)[1];
            double dist = Math.hypot(px - cx, py - cy);
            if (dist <= r + eps) continue;
            cx = px; cy = py; r = 0;
            for (int j = 0; j < i; j++) {
                double qx = p.get(j)[0], qy = p.get(j)[1];
                dist = Math.hypot(qx - cx, qy - cy);
                if (dist <= r + eps) continue;
                cx = (px + qx) / 2; cy = (py + qy) / 2;
                r = Math.hypot(px - qx, py - qy) / 2;
                for (int k = 0; k < j; k++) {
                    double sx = p.get(k)[0], sy = p.get(k)[1];
                    dist = Math.hypot(sx - cx, sy - cy);
                    if (dist <= r + eps) continue;
                    double d = 2 * (px * (qy - sy) + qx * (sy - py) + sx * (py - qy));
                    if (Math.abs(d) < 1e-12) continue;
                    double a2 = px * px + py * py, b2 = qx * qx + qy * qy, c2 = sx * sx + sy * sy;
                    cx = (a2 * (qy - sy) + b2 * (sy - py) + c2 * (py - qy)) / d;
                    cy = (a2 * (sx - qx) + b2 * (px - sx) + c2 * (qx - px)) / d;
                    r = Math.hypot(px - cx, py - cy);
                }
            }
        }
        return new double[]{cx, cy, r};
    }
}
