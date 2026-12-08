class Solution {
    public List<String> restoreIpAddresses(String s) {
        List<String> answers = new ArrayList<>();
        place(s, 0, new ArrayList<>(), answers);
        return answers;
    }

    private void place(String s, int start, List<String> parts, List<String> answers) {
        if (parts.size() == 4) {
            if (start == s.length()) answers.add(String.join(".", parts));
            return;
        }
        for (int length = 1; length <= 3 && start + length <= s.length(); length++) {
            String part = s.substring(start, start + length);
            if (!isValid(part)) continue;
            parts.add(part);
            place(s, start + length, parts, answers);
            parts.remove(parts.size() - 1);
        }
    }

    private boolean isValid(String part) {
        return part.equals("0") || (part.charAt(0) != '0' && Integer.parseInt(part) <= 255);
    }
}
