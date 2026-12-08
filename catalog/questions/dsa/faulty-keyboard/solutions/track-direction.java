class Solution {
    public String finalString(String s) {
        ArrayDeque<Character> text = new ArrayDeque<>();
        boolean flipped = false;
        for (char c : s.toCharArray()) {
            if (c == 'i') {
                flipped = !flipped;
            } else if (flipped) {
                text.addFirst(c);
            } else {
                text.addLast(c);
            }
        }
        StringBuilder out = new StringBuilder();
        for (char c : text) {
            out.append(c);
        }
        if (flipped) {
            out.reverse();
        }
        return out.toString();
    }
}
