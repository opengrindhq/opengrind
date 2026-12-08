#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string smallestWord(string str1, string str2) {
        int n = str1.size(), m = str2.size();
        int size = n + m - 1;
        string word(size, 'a');
        vector<bool> fixed(size, false);
        for (int i = 0; i < n; i++) {
            if (str1[i] == 'T') {
                for (int j = 0; j < m; j++) {
                    int p = i + j;
                    if (fixed[p] && word[p] != str2[j]) return "";
                    word[p] = str2[j];
                    fixed[p] = true;
                }
            }
        }
        for (int i = 0; i < n; i++) {
            if (str1[i] == 'F' && word.compare(i, m, str2) == 0) {
                bool done = false;
                for (int p = i + m - 1; p >= i; p--) {
                    if (!fixed[p]) {
                        word[p] = 'b';
                        fixed[p] = true;
                        done = true;
                        break;
                    }
                }
                if (!done) return "";
            }
        }
        return word;
    }
};
