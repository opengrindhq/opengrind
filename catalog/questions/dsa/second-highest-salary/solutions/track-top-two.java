class Solution {
    public String secondHighestSalary(String[] names, int[] salaries) {
        int top = -1, second = -1;
        String topName = "", secondName = "";
        for (int i = 0; i < names.length; i++) {
            int salary = salaries[i];
            if (salary > top) {
                second = top;
                secondName = topName;
                top = salary;
                topName = names[i];
            } else if (salary < top && salary > second) {
                second = salary;
                secondName = names[i];
            }
        }
        return second >= 0 ? secondName : "";
    }
}
