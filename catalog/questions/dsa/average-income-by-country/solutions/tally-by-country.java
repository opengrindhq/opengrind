class Solution {
    public List<String> averageIncomeByCountry(String[] countries, int[] incomes) {
        Map<String, Long> totals = new HashMap<>();
        Map<String, Integer> counts = new HashMap<>();
        for (int i = 0; i < countries.length; i++) {
            totals.merge(countries[i], (long) incomes[i], Long::sum);
            counts.merge(countries[i], 1, Integer::sum);
        }
        List<String> names = new ArrayList<>(totals.keySet());
        Collections.sort(names);
        List<String> answer = new ArrayList<>();
        for (String name : names) {
            long average = totals.get(name) / counts.get(name);
            answer.add(name + "=" + average);
        }
        return answer;
    }
}
