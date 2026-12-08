class Solution {
    public List<String> ipsWithServerErrors(String[] lines) {
        Set<String> found = new HashSet<>();
        for (String line : lines) {
            String ip = line.substring(0, line.indexOf(' '));
            int close = line.indexOf('"', line.indexOf('"') + 1);
            String status = line.substring(close + 1).trim().split(" ")[0];
            if (status.charAt(0) == '5') found.add(ip);
        }
        return new ArrayList<>(found);
    }
}
