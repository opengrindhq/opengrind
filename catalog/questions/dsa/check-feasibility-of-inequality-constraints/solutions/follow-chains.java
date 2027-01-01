class Solution {
    // An arrow means target < source + gap, or <= when the sign is "<=".
    // '0' stands for the number zero, so a constant is a gap from it.
    private record Arrow(char source, char target, int gap, String sign) {}

    private final Map<Character, List<Arrow>> out = new LinkedHashMap<>();
    private final Set<Character> onChain = new HashSet<>();
    private char start;

    public boolean checkConstraints(String[] constraints) {
        List<Arrow> arrows = new ArrayList<>();
        for (String text : constraints) {
            String[] parts = text.split(" ");
            char left = parts[0].charAt(0);
            String op = parts[1], right = parts[2];
            char other = '0';
            int k = 0;
            if (Character.isLetter(right.charAt(0))) other = right.charAt(0);
            else k = Integer.parseInt(right);
            if (op.charAt(0) == '<') arrows.add(new Arrow(other, left, k, op));
            else arrows.add(new Arrow(left, other, -k, op.replace('>', '<')));
        }
        for (Arrow arrow : arrows) {
            out.computeIfAbsent(arrow.source(), key -> new ArrayList<>()).add(arrow);
        }
        for (char first : out.keySet()) {
            start = first;
            if (clash(start, 0, false)) return false;
        }
        return true;
    }

    private boolean clash(char node, int total, boolean strict) {
        // The chain so far says node < start + total, or <= when no step was strict.
        boolean back = onChain.contains(node);
        if (back) {
            return node == start && (total < 0 || (total == 0 && strict));
        }
        onChain.add(node);
        for (Arrow arrow : out.getOrDefault(node, List.of())) {
            if (clash(arrow.target(), total + arrow.gap(), strict || arrow.sign().equals("<"))) return true;
        }
        onChain.remove(node);
        return false;
    }
}
