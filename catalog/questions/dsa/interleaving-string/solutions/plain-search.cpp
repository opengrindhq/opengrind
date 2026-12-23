#include <string>
using namespace std;

class Solution {
public:
    bool isInterleave(string s1, string s2, string s3) {
        if (s1.size() + s2.size() != s3.size()) return false;
        this->s1 = s1;
        this->s2 = s2;
        this->s3 = s3;
        bool answer = search(0, 0);
        return answer;
    }

private:
    string s1, s2, s3;

    // With i letters of s1 and j letters of s2 used, can the letters left make the rest of s3?
    bool search(int i, int j) {
        int k = i + j;
        if (k == (int)s3.size()) return true;
        char letter = s3[k];
        string source;
        bool fits = false;
        if (i < (int)s1.size() && s1[i] == letter) {
            source = "s1";
            fits = search(i + 1, j);
        }
        if (!fits && j < (int)s2.size() && s2[j] == letter) {
            source = "s2";
            fits = search(i, j + 1);
        }
        return fits;
    }
};
