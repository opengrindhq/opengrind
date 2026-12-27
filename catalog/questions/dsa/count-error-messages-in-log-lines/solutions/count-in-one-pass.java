class Solution {
    public String[] countErrors(String[] lines) {
        Map<String, Integer> counts = new TreeMap<>(); // keeps its keys in message order
        for (String line : lines) {
            String rest = line.substring(line.indexOf(' ') + 1);
            int sep = rest.indexOf(": ");
            String level = rest.substring(0, sep);
            String message = rest.substring(sep + 2);
            if (level.equals("ERROR")) {
                counts.merge(message, 1, Integer::sum);
            }
        }
        String[] result = new String[counts.size()];
        int i = 0;
        for (String key : counts.keySet()) {
            result[i++] = counts.get(key) + " " + key;
        }
        return result;
    }
}
