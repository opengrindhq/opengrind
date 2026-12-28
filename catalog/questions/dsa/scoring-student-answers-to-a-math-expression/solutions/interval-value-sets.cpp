#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int scoreOfStudents(string s, vector<int>& answers) {
        vector<int> nums;
        string ops;
        for (size_t p = 0; p < s.size(); p++) {
            if (p % 2 == 0) nums.push_back(s[p] - '0');
            else ops.push_back(s[p]);
        }
        int n = nums.size();
        // reach[i][j]: every value the numbers i through j can make under some grouping.
        vector<vector<set<long long>>> reach(n, vector<set<long long>>(n));
        for (int i = 0; i < n; i++) reach[i][i].insert(nums[i]);
        for (int length = 2; length <= n; length++)
            for (int i = 0; i + length - 1 < n; i++) {
                int j = i + length - 1;
                set<long long>& values = reach[i][j];
                for (int m = i; m < j; m++) {
                    // The operator after number m runs last, so each side is already one value.
                    char op = ops[m];
                    const set<long long>& left = reach[i][m];
                    const set<long long>& right = reach[m + 1][j];
                    for (long long a : left)
                        for (long long b : right)
                            values.insert(op == '+' ? a + b : a * b);
                }
            }
        // The correct value: finish each product, then add it to the total.
        long long total = 0, term = nums[0];
        for (int k = 0; k + 1 < n; k++) {
            int digit = nums[k + 1];
            if (ops[k] == '*') term *= digit;
            else {
                total += term;
                term = digit;
            }
        }
        long long correct = total + term;
        const set<long long>& anyOrder = reach[0][n - 1];
        int score = 0;
        for (int answer : answers) {
            int points = 0;
            if (answer == correct) points = 5;
            else if (anyOrder.count(answer)) points = 2;
            score += points;
        }
        return score;
    }
};
