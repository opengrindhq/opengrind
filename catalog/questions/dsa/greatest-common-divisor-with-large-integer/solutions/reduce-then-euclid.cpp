#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> gcdQueries(vector<int>& a, vector<string>& b) {
        vector<int> answers;
        for (size_t i = 0; i < a.size(); i++) {
            long long x = a[i];
            long long r = 0;
            for (char ch : b[i]) {
                r = (r * 10 + (ch - '0')) % x;
            }
            long long p = x, q = r;
            while (q != 0) {
                long long t = p % q;
                p = q;
                q = t;
            }
            answers.push_back((int)p);
        }
        return answers;
    }
};
