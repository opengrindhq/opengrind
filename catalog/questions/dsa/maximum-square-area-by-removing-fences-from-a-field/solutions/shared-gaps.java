class Solution {
    public int maximizeSquareArea(int m, int n, int[] h_fences, int[] v_fences) {
        Set<Integer> hGaps = gaps(lines(1, m, h_fences));
        Set<Integer> vGaps = gaps(lines(1, n, v_fences));
        long best = -1;
        for (int d : hGaps) {
            if (vGaps.contains(d)) best = Math.max(best, d);
        }
        if (best < 0) return -1;
        return (int) (best * best % 1000000007L);
    }

    private List<Integer> lines(int first, int last, int[] fences) {
        List<Integer> out = new ArrayList<>();
        out.add(first);
        out.add(last);
        for (int f : fences) out.add(f);
        return out;
    }

    private Set<Integer> gaps(List<Integer> lines) {
        Set<Integer> out = new HashSet<>();
        for (int a : lines)
            for (int b : lines)
                if (b > a) out.add(b - a);
        return out;
    }
}
