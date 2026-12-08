#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int scoreOfStudents(string s, vector<int>& answers) {
        vector<int> nums;
        string ops;
        for (size_t i = 0; i < s.size(); i++) {
            if (i % 2 == 0) nums.push_back(s[i] - '0');
            else ops.push_back(s[i]);
        }
        int n = nums.size();
        vector<vector<set<long long>>> reach(n, vector<set<long long>>(n));
        for (int i = 0; i < n; i++) reach[i][i].insert(nums[i]);
        for (int len = 2; len <= n; len++)
            for (int i = 0; i + len - 1 < n; i++) {
                int j = i + len - 1;
                for (int m = i; m < j; m++)
                    for (long long a : reach[i][m])
                        for (long long b : reach[m + 1][j])
                            reach[i][j].insert(ops[m] == '+' ? a + b : a * b);
            }
        long long total = 0, term = nums[0];
        for (int m = 0; m + 1 < n; m++) {
            if (ops[m] == '*') term *= nums[m + 1];
            else {
                total += term;
                term = nums[m + 1];
            }
        }
        long long correct = total + term;
        const set<long long>& anyOrder = reach[0][n - 1];
        int score = 0;
        for (int a : answers) {
            if (a == correct) score += 5;
            else if (anyOrder.count(a)) score += 2;
        }
        return score;
    }
};
