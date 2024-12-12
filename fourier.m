%%1
fs = 1000; % Sampling frequency
 t = 0:1/ fs :1 -1/ fs ; % Time vector
 x = sin (2* pi *15* t ) + sin (2* pi *45* t ) ; % Composite signal

 X = fft( x ) ; % Compute Fourier Transform
 n = length ( X ) ;
 frequencies = (0: n -1) *( fs / n ) ; % Frequency axis
 magnitude = abs( X / n ) ; % Normalize magnitude

 % Plot the spectrum
 plot ( frequencies (1: n /2) , magnitude (1: n /2) ) ;
 xlabel ("Frequency (Hz)") ;
 ylabel ("Magnitude ") ;
 title ("Spectrum of Composite Signal ") ;
%%-------------------------------------------
%%2
fs = 1000; % Sampling frequency
 t = 0:1/ fs :1 -1/ fs ; % Time vector
 x = sin (2* pi *50* t ) + 3; % Add DC offset

 X = fft( x ) ; % Compute Fourier Transform
 n = length ( X ) ;
 frequencies = (0: n -1) *( fs / n ) ; % Frequency axis
 magnitude = abs( X / n ) ; % Normalize magnitude

 % Plot the spectrum
 plot ( frequencies (1: n /2) , magnitude (1: n /2) ) ;
 xlabel ("Frequency (Hz)") ;
 ylabel ("Magnitude ") ;
 title ("Spectrum with DC Offset ") ;
%%------------------------------------------
%%3
fs = 1000; % Sampling frequency
 t = 0:1/ fs :1 -1/ fs ; % Time vector
 x = sin (2* pi *20* t ) + sin (2* pi *100* t ) ; % Composite signal

 X = fft( x ) ; % Compute Fourier Transform
 n = length ( X ) ;
 frequencies = (0: n -1) *( fs / n ) ; % Frequency axis

 % Create low - pass filter
 H = frequencies <= 50; % Filter for frequencies <= 50 Hz
 X_filtered = X .* H ; % Apply filter in frequency domain

 % Convert back to time domain
 x_filtered = ifft ( X_filtered ) ;

 % Plot original and filtered signals
 subplot (2 ,1 ,1) ;
 plot (t , x ) ;
 title ("Original Signal ") ;
 xlabel ("Time (s)") ;
 ylabel ("Amplitude ") ;

 subplot (2 ,1 ,2) ;
 plot (t , real ( x_filtered ) ) ;
 title ("Filtered Signal ") ;
 xlabel ("Time (s)") ;
 ylabel ("Amplitude ") ;
 %%-------------------------------------
% %4
fs = 1000; % Sampling frequency
t = 0:1/ fs :1 -1/ fs ; % Time vector
 x = sin (2* pi *50* t ) + cos (2* pi *20* t ) ; % Composite signal

 X = fft( x ) ; % Compute Fourier Transform
 n = length ( X ) ;
 frequencies = (0: n -1) *( fs / n ) ; % Frequency axis
 phase = angle ( X ) ; % Compute phase spectrum

 % Plot phase spectrum
 plot ( frequencies (1: n /2) , phase (1: n /2) ) ;
 xlabel ("Frequency (Hz)") ;
 ylabel ("Phase ( radians )") ;
 title ("Phase Spectrum ") ;
%--------------------------------------------
%5
Define parameters
 T = 1; % Period of the square wave (1 Hz -> T=1 second

 f = 1/ T ; % Fundamental frequency
 t = linspace (0 , 10 , 1000) ; % Time vector for 10 seconds
 N = 8; % Number of harmonics to include

 % Initialize square wave reconstruction
 square_wave_reconstruction = zeros ( size ( t ) ) ;
 % Plot A: Square wave and its constituent sinusoids
 figure ;
 hold on ;
 for k = 1:2:(2* N -1) % Odd harmonics only
 harmonic = (4/ pi) * (1/ k ) * sin (2* pi* k * f * t ) ; % Fourier series term
 square_wave_reconstruction = square_wave_reconstruction + harmonic ;
 plot(t, harmonic, 'DisplayName', sprintf('Harmonic k=%d', k)); % Plot individual harmonic
end
plot(t, square(2 * pi * f * t), 'k', 'LineWidth', 2, 'DisplayName', 'Ideal Square Wave');

 title ("Square Wave and Its Constituent Sinusoids ") ;
 xlabel ("Time ") ;
 ylabel ("Amplitude ") ;
 legend show ;
 grid on ;
 hold off ;

 % Plot B: Square wave vs reconstructed waveform
 figure ;
 plot (t , square (2* pi* f * t ) , "k", "LineWidth ", 2 , "DisplayName ", "IdealSquare Wave ") ; % Ideal square wave
 hold on ;
 plot (t , square_wave_reconstruction , "r", "LineWidth ", 1.5 , "DisplayName", " Reconstructed Waveform ") ; % Reconstructed waveform
 title ("Square Wave and Summation of Eight Sinusoids ") ;
 xlabel ("Time ") ;
 ylabel ("Amplitude ") ;
 legend show ;
 grid on ;
 hold off ;

 % Plot C: Frequency spectrum of the square wave
 frequencies = (1:2:(2* N -1) ) * f ; % Odd harmonic frequencies

 magnitudes = (4/ pi) ./ (1:2:(2* N -1) ) ; % Magnitudes of each harmonic

 figure ;
 stem ( frequencies , magnitudes , "b", "LineWidth ", 1.5) ;
 title ("Frequency Spectrum of a 1 Hz Square Wave ") ;
 xlabel ("Frequency (Hz)") ;
 ylabel ("Magnitude ") ;
 grid on ;
%% ---------------------------------
 %%6
 % Parameters
 fs = 1000; % Sampling frequency (Hz)
 duration = 2; % Duration of the signal ( seconds )
 t = 0:1/ fs : duration -1/ fs ; % Time vector

 %A Generate Noise Signal
 noise_signal = randn ( size ( t ) ) ; % Generate Gaussian white noise

 %B Plot Time - Domain Representation
 figure ;
 plot (t , noise_signal ) ;
 xlabel ("Time (s)") ;
 ylabel ("Amplitude ") ;
 title ("Time - Domain Representation of Noise ") ;
 grid on ;

 %C Compute Fourier Transform
 N = length ( noise_signal ) ; % Number of samples
 fft_noise = fft( noise_signal ) ; % Fourier Transform
 frequencies = (0: N -1) *( fs / N ) ; % Frequency axis
 magnitude = abs( fft_noise ) / N ; % Normalize magnitude

 %D Plot Frequency - Domain Representation
 figure ;
 plot ( frequencies (1: N /2) , magnitude (1: N /2) ) ; % Plot only positive
frequencies
 xlabel ("Frequency (Hz)") ;
 ylabel ("Magnitude ") ;
 title ("Frequency - Domain Representation of Noise ") ;
 grid on ;
