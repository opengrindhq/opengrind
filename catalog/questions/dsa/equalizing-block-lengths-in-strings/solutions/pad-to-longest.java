class Solution {
    public int minAdditions(String s) {
        List<Integer> lengths = new ArrayList<>();
        int i = 0;
        while (i < s.length()) {
            int j = i;
            while (j < s.length() && s.charAt(j) == s.charAt(i)) j++;
            lengths.add(j - i);
            i = j;
        }
        int longest = Collections.max(lengths);
        int total = 0;
        for (int length : lengths) {
            int gap = longest - length;
            total += gap;
        }
        return total;
    }
}
