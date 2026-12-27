class Solution {
    public List<String> ipsWithServerErrors(String[] lines) {
        Set<String> found = new HashSet<>();
        for (String line : lines) {
            int open = line.indexOf('"'), close = line.indexOf('"', open + 1); // the only two quotes are around the request
            String before = line.substring(0, open), after = line.substring(close + 1);
            String ip = before.trim().split(" ")[0];
            String status = after.trim().split(" ")[0];
            boolean serverError = status.charAt(0) == '5';
            if (serverError) found.add(ip);
        }
        return new ArrayList<>(found);
    }
}
