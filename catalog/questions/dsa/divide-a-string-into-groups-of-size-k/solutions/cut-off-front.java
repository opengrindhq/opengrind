class Solution {
    public List<String> divideString(String s, int k, char fill) {
        List<String> groups = new ArrayList<>();
        String rest = s;
        while (!rest.isEmpty()) {
            StringBuilder group = new StringBuilder(rest.substring(0, Math.min(k, rest.length())));
            // Everything after the group is copied into a new string.
            rest = rest.substring(group.length());
            int missing = k - group.length();
            for (int j = 0; j < missing; j++) {
                group.append(fill);
            }
            groups.add(group.toString());
        }
        return groups;
    }
}
