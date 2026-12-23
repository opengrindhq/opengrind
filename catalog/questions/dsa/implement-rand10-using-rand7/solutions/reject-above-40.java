class Solution extends Rand7 {
    public Solution() {}

    public int rand10() {
        while (true) {
            int a = rand7();
            int b = rand7();
            int x = (a - 1) * 7 + b; // every number from 1 to 49 is equally likely
            if (x <= 40) return (x - 1) % 10 + 1; // four full rows of ten
        }
    }
}
