class Solution {
    public String dayOfTheWeek(int day, int month, int year) {
        String[] names = {"Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"};
        int[] offsets = {0, 3, 2, 5, 0, 3, 5, 1, 4, 6, 2, 4};
        if (month < 3) {
            year--;
        }
        int index = (year + year / 4 - year / 100 + year / 400 + offsets[month - 1] + day) % 7;
        return names[index];
    }
}
