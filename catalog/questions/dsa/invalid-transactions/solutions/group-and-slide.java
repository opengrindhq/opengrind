class Solution {
    public List<String> invalidTransactions(String[] transactions) {
        int n = transactions.length;
        int[] time = new int[n];
        int[] amount = new int[n];
        String[] name = new String[n];
        String[] city = new String[n];
        Map<String, List<Integer>> byName = new HashMap<>();
        Set<Integer> flagged = new TreeSet<>();
        for (int i = 0; i < n; i++) {
            String[] parts = transactions[i].split(",");
            name[i] = parts[0];
            time[i] = Integer.parseInt(parts[1]);
            amount[i] = Integer.parseInt(parts[2]);
            city[i] = parts[3];
            if (amount[i] > 1000) {
                flagged.add(i);
            }
            byName.computeIfAbsent(name[i], k -> new ArrayList<>()).add(i);
        }

        for (List<Integer> group : byName.values()) {
            group.sort(Comparator.comparingInt(k -> time[k]));
            int m = group.size();
            Map<String, Integer> cityCount = new HashMap<>();
            int lo = 0, hi = 0;
            for (int i : group) {
                int earliest = time[i] - 60, latest = time[i] + 60;
                while (hi < m && time[group.get(hi)] <= latest) {
                    cityCount.merge(city[group.get(hi)], 1, Integer::sum);
                    hi++;
                }
                while (time[group.get(lo)] < earliest) {
                    cityCount.merge(city[group.get(lo)], -1, Integer::sum);
                    lo++;
                }
                int inWindow = hi - lo;
                int sameCity = cityCount.get(city[i]);
                int others = inWindow - sameCity;
                if (others > 0) {
                    flagged.add(i);
                }
            }
        }

        List<String> out = new ArrayList<>();
        for (int i : flagged) {
            out.add(transactions[i]);
        }
        return out;
    }
}
