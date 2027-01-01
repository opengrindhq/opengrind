class Solution {
    public List<String> charCounts(String s) {
        char[] ordered = s.toCharArray();
        Arrays.sort(ordered); // every character of s, lowest code first
        List<String> out = new ArrayList<>();
        int start = 0;
        while (start < ordered.length) {
            char c = ordered[start];
            int end = start;
            while (end < ordered.length && ordered[end] == c) end++;
            int length = end - start;
            if (c != ' ') out.add(c + " " + length);
            start = end;
        }
        return out;
    }
}
