class Solution {
    public List<String> averageIncomeByCountry(String[] countries, int[] incomes) {
        Set<String> names = new TreeSet<>(Arrays.asList(countries));
        List<String> answer = new ArrayList<>();
        for (String name : names) {
            long total = 0;
            int count = 0;
            for (int i = 0; i < countries.length; i++) {
                if (countries[i].equals(name)) {
                    total += incomes[i];
                    count += 1;
                }
            }
            long average = total / count;
            answer.add(name + "=" + average);
        }
        return answer;
    }
}
