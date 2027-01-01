class Solution {
    public int maxMatched(int[] g, int[] s) {
        int[] needs = g.clone();
        int[] sizes = s.clone();
        Arrays.sort(needs);
        Arrays.sort(sizes);

        // Place 0 holds the even ones, place 1 the odd ones, each from smallest to largest.
        List<List<Integer>> kids = List.of(new ArrayList<>(), new ArrayList<>());
        List<List<Integer>> cookies = List.of(new ArrayList<>(), new ArrayList<>());
        for (int need : needs) kids.get(need % 2).add(need);
        for (int size : sizes) cookies.get(size % 2).add(size);

        int[] fed = new int[2];
        for (int parity = 0; parity < 2; parity++) {
            for (int size : cookies.get(parity)) {
                if (fed[parity] == kids.get(parity).size()) break; // every child in this group has a cookie
                int need = kids.get(parity).get(fed[parity]); // the waiting child who needs least
                if (size >= need) fed[parity]++;
            }
        }
        return fed[0] + fed[1];
    }
}
