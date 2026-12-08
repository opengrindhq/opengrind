class Solution {
    public String secondHighestSalary(String[] names, int[] salaries) {
        int best = -1, second = -1;
        String bestName = "", secondName = "";
        for (int i = 0; i < names.length; i++) {
            int salary = salaries[i];
            if (salary > best) {
                second = best;
                secondName = bestName;
                best = salary;
                bestName = names[i];
            } else if (salary < best && salary > second) {
                second = salary;
                secondName = names[i];
            }
        }
        return second >= 0 ? secondName : "";
    }
}
