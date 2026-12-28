class Solution {
    public List<String> findHighAccessEmployees(List<List<String>> accessTimes) {
        Map<String, List<Integer>> minutesByName = new HashMap<>();
        for (List<String> entry : accessTimes) {
            String stamp = entry.get(1);
            int hour = Integer.parseInt(stamp.substring(0, 2)), minute = Integer.parseInt(stamp.substring(2));
            int minutes = hour * 60 + minute;
            minutesByName.computeIfAbsent(entry.get(0), k -> new ArrayList<>()).add(minutes);
        }
        List<String> high = new ArrayList<>();
        for (Map.Entry<String, List<Integer>> e : minutesByName.entrySet()) {
            List<Integer> times = e.getValue();
            Collections.sort(times);
            for (int i = 0; i + 2 < times.size(); i++) {
                // Three accesses share a one-hour period when the first and the third are less than 60 minutes apart.
                int earliest = times.get(i), latest = times.get(i + 2);
                int span = latest - earliest;
                if (span < 60) {
                    high.add(e.getKey());
                    break;
                }
            }
        }
        return high;
    }
}
