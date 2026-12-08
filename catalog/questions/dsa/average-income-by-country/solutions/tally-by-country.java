class Solution {
    public List<String> averageIncomeByCountry(String[] countries, int[] incomes) {
        Map<String, Long> totals = new TreeMap<>();
        Map<String, Integer> counts = new TreeMap<>();
        for (int i = 0; i < countries.length; i++) {
            totals.merge(countries[i], (long) incomes[i], Long::sum);
            counts.merge(countries[i], 1, Integer::sum);
        }
        List<String> out = new ArrayList<>();
        for (String name : totals.keySet()) {
            out.add(name + "=" + totals.get(name) / counts.get(name));
        }
        return out;
    }
}
