class Solution {
    public String[] countErrors(String[] lines) {
        Map<String, Integer> counts = new TreeMap<>();
        for (String line : lines) {
            String rest = line.substring(line.indexOf(' ') + 1);
            int sep = rest.indexOf(": ");
            if (rest.substring(0, sep).equals("ERROR")) {
                counts.merge(rest.substring(sep + 2), 1, Integer::sum);
            }
        }
        String[] result = new String[counts.size()];
        int i = 0;
        for (Map.Entry<String, Integer> entry : counts.entrySet()) {
            result[i++] = entry.getValue() + " " + entry.getKey();
        }
        return result;
    }
}
