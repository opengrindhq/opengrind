class Solution {
    public int[] powerfulIntegers(int x, int y, int bound) {
        List<Integer> px = powers(x, bound), py = powers(y, bound);
        TreeSet<Integer> found = new TreeSet<>();
        for (int a : px) {
            for (int b : py) {
                int total = a + b;
                if (total <= bound) found.add(total);
            }
        }
        int[] out = new int[found.size()];
        int i = 0;
        for (int v : found) out[i++] = v;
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
