class Solution {
    private static final java.util.regex.Pattern RECORD = java.util.regex.Pattern.compile("[ \\t\\r\\n]*\\{[ \\t\\r\\n]*\"status\"[ \\t\\r\\n]*:[ \\t\\r\\n]*\"(success|failed)\"[ \\t\\r\\n]*\\}[ \\t\\r\\n]*");
    public int[] countDeployments(String[] entries) {
        int[] counts = new int[3];
        for (String entry : entries) {
            java.util.regex.Matcher match = RECORD.matcher(entry);
            if (!match.matches()) {
                counts[2]++;
            } else if (match.group(1).equals("success")) {
                counts[0]++;
            } else {
                counts[1]++;
            }
        }
        return counts;
    }
}
