class ComplexNumber {
    private int real;
    private int imag;

    public ComplexNumber(int real, int imag) {
        this.real = real;
        this.imag = imag;
    }

    public void plus(int real, int imag) {
        this.real += real;
        this.imag += imag;
    }

    public void multiply(int real, int imag) {
        // The four products all read the old parts. Each name says old part first, then given part.
        int realReal = this.real * real;
        int realImag = this.real * imag;
        int imagReal = this.imag * real;
        int imagImag = this.imag * imag;
        // i times i is -1, so the product of the two imaginary parts is taken away.
        int newReal = realReal - imagImag;
        int newImag = realImag + imagReal;
        this.real = newReal;
        this.imag = newImag;
    }

    public String print() {
        return real + " + i" + imag;
    }
}
