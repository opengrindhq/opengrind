class Solution {
    public List<String> reconcile(String[] start, String[] transactions, String[] ending) {
        TreeMap<String, Long> diff = new TreeMap<>();
        for (String record : start) {
            String[] parts = record.split(":");
            diff.merge(parts[0], Long.parseLong(parts[1]), Long::sum);
        }
        for (String record : transactions) {
            String[] parts = record.split(":");
            diff.merge(parts[0], Long.parseLong(parts[1]), Long::sum);
        }
        for (String record : ending) {
            String[] parts = record.split(":");
            diff.merge(parts[0], -Long.parseLong(parts[1]), Long::sum);
        }
        List<String> report = new ArrayList<>();
        for (Map.Entry<String, Long> entry : diff.entrySet()) {
            if (entry.getValue() != 0) {
                report.add(entry.getKey() + ":" + entry.getValue());
            }
        }
        return report;
    }
}
