class Solution {
    public int shortestWay(String source, String target) {
        Set<Character> inSource = new HashSet<>();
        for (char c : source.toCharArray()) inSource.add(c);
        for (char c : target.toCharArray()) {
            if (!inSource.contains(c)) return -1;
        }
        int passes = 0;
        int start = 0;  // where the next piece begins in target
        while (start < target.length()) {
            passes++;
            int end = start;
            for (int i = 0; i < source.length(); i++) {
                char ch = source.charAt(i);
                if (end < target.length() && ch == target.charAt(end)) end++;
            }
            start = end;
        }
        return passes;
    }
}
