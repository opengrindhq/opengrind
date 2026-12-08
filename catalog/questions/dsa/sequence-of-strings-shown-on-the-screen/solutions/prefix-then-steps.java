class Solution {
    public List<String> stringSequence(String target) {
        List<String> out = new ArrayList<>();
        for (int i = 0; i < target.length(); i++) {
            String prefix = target.substring(0, i);
            int steps = target.charAt(i) - 'a';
            for (int j = 0; j <= steps; j++) {
                out.add(prefix + (char) ('a' + j));
            }
        }
        return out;
    }
}
