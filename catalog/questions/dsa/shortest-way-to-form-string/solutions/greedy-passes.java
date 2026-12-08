class Solution {
    public int shortestWay(String source, String target) {
        Set<Character> inSource = new HashSet<>();
        for (char c : source.toCharArray()) inSource.add(c);
        for (char c : target.toCharArray()) {
            if (!inSource.contains(c)) return -1;
        }
        int passes = 0, j = 0;
        while (j < target.length()) {
            passes++;
            for (int i = 0; i < source.length() && j < target.length(); i++) {
                if (source.charAt(i) == target.charAt(j)) j++;
            }
        }
        return passes;
    }
}
