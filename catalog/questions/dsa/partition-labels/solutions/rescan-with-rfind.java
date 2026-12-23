class Solution {
    public List<Integer> partitionLabels(String s) {
        List<Integer> sizes = new ArrayList<>();
        int start = 0;
        while (start < s.length()) {
            int end = start;
            int i = start;
            while (i <= end) {
                // Every copy of this letter has to fall inside the piece.
                char ch = s.charAt(i);
                int last = s.lastIndexOf(ch);
                end = Math.max(end, last);
                i++;
            }
            sizes.add(end - start + 1);
            start = end + 1;
        }
        return sizes;
    }
}
