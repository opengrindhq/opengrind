class Solution {
public:
    void findSecret(vector<string>& words, Master& master) {
        for (const string& w : words)
            if (master.guess(w) == (int)w.size()) return;
    }
};
