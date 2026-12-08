class Solution {
    public List<List<String>> displayTable(String[][] orders) {
        TreeSet<String> foodSet = new TreeSet<>();
        for (String[] order : orders) foodSet.add(order[2]);
        List<String> items = new ArrayList<>(foodSet);
        Map<String, Integer> column = new HashMap<>();
        for (int c = 0; c < items.size(); c++) column.put(items.get(c), c);
        // Table number -> one count per item, in column order.
        TreeMap<Integer, int[]> tallies = new TreeMap<>();
        for (String[] order : orders) {
            int number = Integer.parseInt(order[1]);
            int[] tally = tallies.computeIfAbsent(number, key -> new int[items.size()]);
            tally[column.get(order[2])]++;
        }
        List<List<String>> rows = new ArrayList<>();
        List<String> header = new ArrayList<>();
        header.add("Table");
        header.addAll(items);
        rows.add(header);
        for (Map.Entry<Integer, int[]> entry : tallies.entrySet()) {
            List<String> line = new ArrayList<>();
            line.add(String.valueOf(entry.getKey()));
            for (int count : entry.getValue()) line.add(String.valueOf(count));
            rows.add(line);
        }
        return rows;
    }
}
