class Solution {
public:
    long long countCommittees(int men, int women) {
        // Picks in order, divided by the 6 orders each trio comes up in.
        auto choose3 = [](long long n) { return n * (n - 1) * (n - 2) / 6; };
        long long total = choose3((long long)men + women);
        long long allMen = choose3(men);
        long long allWomen = choose3(women);
        long long mixed = total - allMen - allWomen;
        return mixed;
    }
};
