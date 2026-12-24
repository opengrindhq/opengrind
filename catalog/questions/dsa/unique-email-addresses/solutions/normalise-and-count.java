class Solution {
    public int numUniqueEmails(String[] emails) {
        Set<String> seen = new HashSet<>();
        for (String email : emails) {
            int at = email.indexOf('@');
            StringBuilder name = new StringBuilder();
            for (int i = 0; i < at; i++) {
                char c = email.charAt(i);
                if (c == '+') break;  // the first plus ends the name
                if (c != '.') name.append(c);
            }
            String mailbox = name + email.substring(at);  // the domain keeps its dots
            seen.add(mailbox);  // a mailbox already in the set changes nothing
        }
        return seen.size();
    }
}
