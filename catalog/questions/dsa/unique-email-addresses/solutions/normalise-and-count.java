class Solution {
    public int numUniqueEmails(String[] emails) {
        Set<String> seen = new HashSet<>();
        for (String email : emails) {
            int at = email.indexOf('@');
            StringBuilder kept = new StringBuilder();
            for (int i = 0; i < at; i++) {
                char c = email.charAt(i);
                if (c == '+') break;
                if (c != '.') kept.append(c);
            }
            seen.add(kept.toString() + email.substring(at));
        }
        return seen.size();
    }
}
