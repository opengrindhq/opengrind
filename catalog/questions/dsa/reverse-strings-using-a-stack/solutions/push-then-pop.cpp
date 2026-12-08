#include <stack>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> reverseStrings(vector<string>& strings) {
        vector<string> result;
        for (const string& s : strings) {
            stack<char> st;
            for (char c : s) st.push(c);
            string out;
            while (!st.empty()) {
                out += st.top();
                st.pop();
            }
            result.push_back(out);
        }
        return result;
    }
};
