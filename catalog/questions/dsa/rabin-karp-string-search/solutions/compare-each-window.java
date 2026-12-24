class Solution {
    public int[] findOccurrences(String text, String pattern) {
        int n = text.length(), m = pattern.length();
        List<Integer> found = new ArrayList<>();
        for (int i = 0; i <= n - m; i++) {
            int j = 0;
            while (j < m && text.charAt(i + j) == pattern.charAt(j)) j++;
            if (j == m) found.add(i);
        }
        return found.stream().mapToInt(Integer::intValue).toArray();
    }
}
