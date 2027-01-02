class Solution {
    private static class Leaf {
        String code;
        int time;

        Leaf(String code, int time) {
            this.code = code;
            this.time = time;
        }
    }

    private int n;
    private double best;
    private double[] p; // rarest first
    private List<Leaf> leaves;

    public double minExpectedTime(double[] probs) {
        n = probs.length;
        p = probs.clone();
        Arrays.sort(p);
        best = Double.POSITIVE_INFINITY;
        leaves = new ArrayList<>();
        leaves.add(new Leaf("", 0));
        grow(0);
        return Math.round(best * 100000) / 100000.0;
    }

    // The likeliest symbol takes the quickest code, and so on down.
    private void price() {
        List<Leaf> quickest = new ArrayList<>(leaves);
        quickest.sort((x, y) -> x.time - y.time);
        double cost = 0;
        for (int i = 0; i < n; i++) cost += p[n - 1 - i] * quickest.get(i).time;
        best = Math.min(best, cost);
    }

    // Leaves before i are settled. Leaf i stays a leaf, or splits into an A child and a B child.
    private void grow(int i) {
        if (i == leaves.size()) {
            if (i == n) price();
            return;
        }
        grow(i + 1);
        if (leaves.size() < n) {
            Leaf leaf = leaves.get(i);
            leaves.set(i, new Leaf(leaf.code + "A", leaf.time + 1));
            leaves.add(i + 1, new Leaf(leaf.code + "B", leaf.time + 2));
            grow(i);
            leaves.remove(i + 1);
            leaves.set(i, leaf);
        }
    }
}
