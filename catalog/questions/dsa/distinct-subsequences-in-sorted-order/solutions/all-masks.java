class Solution {
    public List<String> distinctSubsequencesSorted(String s) {
        int n = s.length();
        Set<String> found = new HashSet<>();
        for (int mask = 0; mask < (1 << n); mask++) {
            // Digit i of the mask says whether to keep the letter at position i.
            int[] keep = new int[n];
            for (int i = 0; i < n; i++) keep[i] = mask >> i & 1;
            StringBuilder text = new StringBuilder();
            for (int i = 0; i < n; i++) {
                if (keep[i] == 1) text.append(s.charAt(i));
            }
            found.add(text.toString());
        }
        List<String> results = new ArrayList<>(found);
        Collections.sort(results);
        return results;
    }
}
