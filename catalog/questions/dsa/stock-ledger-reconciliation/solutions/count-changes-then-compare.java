class Solution {
    public List<String> reconcile(String[] start, String[] transactions, String[] ending) {
        // A TreeMap keeps its names sorted, so the report needs no sort of its own.
        TreeMap<String, Long> diff = new TreeMap<>();
        for (String record : start) apply(diff, record, 1);
        for (String record : transactions) apply(diff, record, 1);
        // A final count is what the stock should hold, so it is taken away.
        for (String record : ending) apply(diff, record, -1);
        List<String> report = new ArrayList<>();
        for (Map.Entry<String, Long> entry : diff.entrySet()) {
            String stock = entry.getKey();
            long total = entry.getValue();
            if (total != 0) report.add(stock + ":" + total);
        }
        return report;
    }

    private void apply(TreeMap<String, Long> diff, String record, long sign) {
        String[] parts = record.split(":");
        String name = parts[0];
        long before = diff.getOrDefault(name, 0L);
        long change = sign * Long.parseLong(parts[1]);
        long total = before + change;
        diff.put(name, total);
    }
}
