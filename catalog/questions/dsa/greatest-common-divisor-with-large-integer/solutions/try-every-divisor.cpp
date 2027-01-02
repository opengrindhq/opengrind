#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> gcdQueries(vector<int>& a, vector<string>& b) {
        vector<int> answers;
        for (size_t i = 0; i < a.size(); i++) {
            int x = a[i];
            int answer = 1;
            // The first number that divides both is the largest, since d counts down.
            for (int d = x; d > 0; d--) {
                int over = x % d;
                if (over != 0) continue;
                long long left = remainder(b[i], d);
                if (left == 0) {
                    answer = d;
                    break;
                }
            }
            answers.push_back(answer);
        }
        return answers;
    }

private:
    long long remainder(const string& digits, int d) {
        long long r = 0;
        for (char ch : digits) {
            long long value = r * 10 + (ch - '0');
            r = value % d;
        }
        return r;
    }
};
