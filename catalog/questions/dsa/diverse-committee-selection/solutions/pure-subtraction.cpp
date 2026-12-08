class Solution {
public:
    long long countCommittees(int men, int women) {
        auto choose3 = [](long long n) { return n * (n - 1) * (n - 2) / 6; };
        return choose3((long long)men + women) - choose3(men) - choose3(women);
    }
};
