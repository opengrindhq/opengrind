class Solution {
    public int[] powerfulIntegers(int x, int y, int bound) {
        List<Integer> px = powers(x, bound), py = powers(y, bound);
        Set<Integer> lookup = new HashSet<>(py);
        List<Integer> found = new ArrayList<>();
        for (int v = 1; v <= bound; v++) {
            for (int a : px) {
                int rest = v - a;
                if (lookup.contains(rest)) {
                    found.add(v);
                    break;
                }
            }
        }
        int[] out = new int[found.size()];
        for (int i = 0; i < out.length; i++) out[i] = found.get(i);
        return out;
    }

    private List<Integer> powers(int base, int bound) {
        List<Integer> out = new ArrayList<>();
        for (long p = 1; p <= bound; p *= base) {
            out.add((int) p);
            if (base == 1) break;
        }
        return out;
    }
}
