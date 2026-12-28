class Solution {
    public List<String> stringSequence(String target) {
        List<String> out = new ArrayList<>();
        for (int i = 0; i < target.length(); i++) {
            String prefix = target.substring(0, i);
            int steps = target.charAt(i) - 'a';
            int presses = 1 + steps;  // one Key 1 press, then one Key 2 press for each step
            for (int j = 0; j < presses; j++) {
                char last = (char) ('a' + j);
                String screen = prefix + last;
                out.add(screen);
            }
        }
        return out;
    }
}
