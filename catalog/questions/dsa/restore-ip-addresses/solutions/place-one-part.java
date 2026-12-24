class Solution {
    public List<String> restoreIpAddresses(String s) {
        List<String> answers = new ArrayList<>();
        List<String> parts = new ArrayList<>(); // the parts taken so far, shared by every call
        place(s, 0, parts, answers);
        return answers;
    }

    private void place(String s, int start, List<String> parts, List<String> answers) {
        if (parts.size() == 4) {
            if (start == s.length()) {
                String address = String.join(".", parts);
                answers.add(address);
            }
            return;
        }
        for (int length = 1; length <= 3; length++) {
            int end = start + length;
            if (end > s.length()) break;
            String part = s.substring(start, end);
            int value = Integer.parseInt(part);
            boolean leadingZero = length > 1 && part.charAt(0) == '0';
            boolean allowed = value <= 255 && !leadingZero;
            if (!allowed) continue;
            parts.add(part);
            place(s, end, parts, answers);
            parts.remove(parts.size() - 1);
        }
    }
}
