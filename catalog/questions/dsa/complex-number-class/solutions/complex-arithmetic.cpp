#include <string>
using namespace std;

class ComplexNumber {
    long long real, imag;
public:
    ComplexNumber(int real, int imag) : real(real), imag(imag) {}

    void plus(int real, int imag) {
        this->real += real;
        this->imag += imag;
    }

    void multiply(int real, int imag) {
        // The four products all read the old parts. Each name says old part first, then given part.
        long long realReal = this->real * real;
        long long realImag = this->real * imag;
        long long imagReal = this->imag * real;
        long long imagImag = this->imag * imag;
        // i times i is -1, so the product of the two imaginary parts is taken away.
        long long newReal = realReal - imagImag;
        long long newImag = realImag + imagReal;
        this->real = newReal;
        this->imag = newImag;
    }

    string print() { return to_string(real) + " + i" + to_string(imag); }
};
